using AutoPartsManagement.Data.Context;
using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Interfaces;
using AutoPartsManagement.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsManagement.Services.Implementations;

/// <summary>
/// Nghiệp vụ xuất kho (phiếu xuất ngoài đơn bán online: bán tại quầy, xưởng, bảo hành, hàng hỏng, trả NCC).
/// Quy trình: Chờ xuất -> Đã xuất (kiểm tra đủ tồn, trừ kho, ghi thẻ kho). Phiếu chưa xuất có thể hủy.
/// </summary>
public class ExportService : IExportService
{
    private const int MaxLines = 100;
    private const int MaxQuantity = 10_000;

    private readonly ApplicationDbContext _db;

    public ExportService(ApplicationDbContext db)
    {
        _db = db;
    }

    public Task<PagedResult<StockExport>> GetPagedAsync(ExportStatus? status, ExportReason? reason, int page, int pageSize)
    {
        IQueryable<StockExport> query = _db.StockExports
            .AsNoTracking()
            .Include(e => e.Details);

        if (status.HasValue) query = query.Where(e => e.Status == status.Value);
        if (reason.HasValue) query = query.Where(e => e.Reason == reason.Value);

        return query.OrderByDescending(e => e.ExportDate).ThenByDescending(e => e.Id).ToPagedResultAsync(page, pageSize);
    }

    public Task<StockExport?> GetByIdAsync(int id) =>
        _db.StockExports
            .AsNoTracking()
            .Include(e => e.Details).ThenInclude(d => d.Product).ThenInclude(p => p!.Location)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<Dictionary<ExportStatus, int>> CountByStatusAsync()
    {
        var counts = await _db.StockExports
            .GroupBy(e => e.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();
        return Enum.GetValues<ExportStatus>()
            .ToDictionary(s => s, s => counts.FirstOrDefault(c => c.Status == s)?.Count ?? 0);
    }

    public async Task<(ServiceResult Result, int ExportId)> CreateAsync(ExportReason reason, string? receiver, string? notes,
        IReadOnlyList<ExportLine> lines, bool exportNow)
    {
        if (!Enum.IsDefined(reason))
            return (ServiceResult.Failure("Vui lòng chọn lý do xuất kho.", "Reason"), 0);

        var valid = lines.Where(l => l.ProductId > 0).ToList();
        if (valid.Count == 0)
            return (ServiceResult.Failure("Phiếu xuất phải có ít nhất 1 sản phẩm."), 0);
        if (valid.Count > MaxLines)
            return (ServiceResult.Failure($"Mỗi phiếu tối đa {MaxLines} dòng."), 0);
        if (valid.Any(l => l.Quantity < 1 || l.Quantity > MaxQuantity))
            return (ServiceResult.Failure("Số lượng mỗi dòng phải từ 1 đến 10.000."), 0);
        if (valid.GroupBy(l => l.ProductId).Any(g => g.Count() > 1))
            return (ServiceResult.Failure("Mỗi sản phẩm chỉ nên xuất hiện 1 dòng trong phiếu. Vui lòng gộp lại."), 0);

        var ids = valid.Select(l => l.ProductId).ToList();
        var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        if (products.Count != ids.Count)
            return (ServiceResult.Failure("Có sản phẩm không tồn tại."), 0);

        if (exportNow)
        {
            var shortage = CheckStock(valid.Select(l => (l.ProductId, l.Quantity)), products);
            if (shortage != null) return (ServiceResult.Failure(shortage), 0);
        }

        await using var tx = await _db.Database.BeginTransactionAsync();

        var export = new StockExport
        {
            Reason = reason,
            Receiver = string.IsNullOrWhiteSpace(receiver) ? null : receiver.Trim(),
            Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            ExportDate = DateTime.Now,
            CreatedAt = DateTime.Now,
            Status = ExportStatus.Pending
        };
        foreach (var l in valid)
            export.Details.Add(new StockExportDetail { ProductId = l.ProductId, Quantity = l.Quantity, UnitPrice = products[l.ProductId].Price });
        export.TotalAmount = export.Details.Sum(d => d.Quantity * d.UnitPrice);

        _db.StockExports.Add(export);
        await _db.SaveChangesAsync(); // lưu để có mã phiếu (ghi vào thẻ kho)

        if (exportNow)
        {
            ApplyExport(export, products);
            await _db.SaveChangesAsync();
        }
        await tx.CommitAsync();

        return (ServiceResult.Success(exportNow
            ? $"Đã tạo phiếu xuất {Code(export.Id)} và trừ tồn kho."
            : $"Đã tạo phiếu xuất {Code(export.Id)} (chờ xuất)."), export.Id);
    }

    public async Task<ServiceResult> CompleteAsync(int id)
    {
        var export = await _db.StockExports.Include(e => e.Details).FirstOrDefaultAsync(e => e.Id == id);
        if (export == null) return ServiceResult.Failure("Không tìm thấy phiếu xuất.");
        if (export.Status != ExportStatus.Pending)
            return ServiceResult.Failure("Phiếu đã xuất hoặc đã hủy.");

        var ids = export.Details.Select(d => d.ProductId).ToList();
        var products = await _db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

        var shortage = CheckStock(export.Details.Select(d => (d.ProductId, d.Quantity)), products);
        if (shortage != null) return ServiceResult.Failure(shortage);

        ApplyExport(export, products);
        await _db.SaveChangesAsync();
        return ServiceResult.Success($"Đã xuất kho phiếu {Code(id)}, tồn kho đã được trừ.");
    }

    public async Task<ServiceResult> CancelAsync(int id)
    {
        var export = await _db.StockExports.FindAsync(id);
        if (export == null) return ServiceResult.Failure("Không tìm thấy phiếu xuất.");
        if (export.Status != ExportStatus.Pending)
            return ServiceResult.Failure("Chỉ hủy được phiếu đang chờ xuất.");

        export.Status = ExportStatus.Cancelled;
        await _db.SaveChangesAsync();
        return ServiceResult.Success($"Đã hủy phiếu xuất {Code(id)}.");
    }

    /// <summary>Mã phiếu xuất hiển thị cho người dùng, vd PX-0007.</summary>
    public static string Code(int id) => $"PX-{id:D4}";

    /// <summary>Lý do xuất bằng tiếng Việt (dùng cho giao diện và ghi chú thẻ kho).</summary>
    public static string ReasonText(ExportReason reason) => reason switch
    {
        ExportReason.CounterSale => "Bán tại quầy",
        ExportReason.Workshop => "Xuất cho xưởng sửa chữa",
        ExportReason.Warranty => "Đổi bảo hành",
        ExportReason.Damaged => "Hàng hỏng / hủy",
        ExportReason.ReturnSupplier => "Trả nhà cung cấp",
        _ => "Khác"
    };

    /// <summary>Trả về thông báo lỗi nếu có món không đủ tồn kho để xuất; null = đủ hàng.</summary>
    private static string? CheckStock(IEnumerable<(int ProductId, int Quantity)> lines, Dictionary<int, Product> products)
    {
        foreach (var (productId, qty) in lines)
        {
            if (!products.TryGetValue(productId, out var p))
                return "Có sản phẩm không còn tồn tại.";
            if (p.Stock < qty)
                return $"\"{p.Name}\" chỉ còn {p.Stock} trong kho, không đủ để xuất {qty}.";
        }
        return null;
    }

    /// <summary>Trừ tồn kho, ghi thẻ kho, báo Admin món sắp hết / hết hàng và chuyển phiếu sang Đã xuất.</summary>
    private void ApplyExport(StockExport export, Dictionary<int, Product> products)
    {
        foreach (var d in export.Details)
        {
            var p = products[d.ProductId];
            var before = p.Stock;
            p.Stock -= d.Quantity;
            p.UpdatedAt = DateTime.Now;
            StockLedger.Record(_db, p, -d.Quantity, StockMovementType.Export, export.Id, ReasonText(export.Reason));

            if (p.Stock <= 0)
                _db.Notifications.Add(StockNotification(p, NotificationTypes.OutOfStock, "Hết hàng",
                    $"\"{p.Name}\" ({p.PartNumber}) đã hết hàng sau phiếu xuất {Code(export.Id)}. Cần nhập thêm."));
            else if (p.Stock <= InventoryRules.LowStockThreshold && before > InventoryRules.LowStockThreshold)
                _db.Notifications.Add(StockNotification(p, NotificationTypes.LowStock, "Sắp hết hàng",
                    $"\"{p.Name}\" ({p.PartNumber}) chỉ còn {p.Stock} sản phẩm sau phiếu xuất {Code(export.Id)}."));
        }
        export.Status = ExportStatus.Completed;
        export.CompletedAt = DateTime.Now;
    }

    private static Notification StockNotification(Product p, string type, string title, string message) => new()
    {
        Type = type,
        Title = $"{title}: {p.Name}",
        Message = message,
        Link = $"/Imports/Create?productId={p.Id}",
        ProductId = p.Id,
        CreatedAt = DateTime.Now
    };
}
