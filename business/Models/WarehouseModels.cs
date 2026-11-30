using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;

namespace AutoPartsManagement.Services.Models;

/// <summary>Một dòng phụ tùng khi tạo phiếu xuất kho.</summary>
public class ExportLine
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

/// <summary>Vị trí kệ kèm số mặt hàng và tổng số lượng đang để ở kệ đó.</summary>
public record LocationSummary(WarehouseLocation Location, int ProductCount, int TotalQuantity);

/// <summary>Một dòng trong thẻ kho.</summary>
public record StockCardRow(DateTime At, StockMovementType Type, int? ReferenceId, int In, int Out, int StockAfter, string? Note);

/// <summary>Thẻ kho của một phụ tùng: tồn trước khi có lịch sử, các lần nhập / xuất và tổng cộng.</summary>
public class StockCard
{
    public Product Product { get; init; } = null!;

    /// <summary>Tồn kho trước dòng đầu tiên của thẻ kho (hàng có sẵn từ dữ liệu cũ).</summary>
    public int OpeningStock { get; init; }

    /// <summary>Các dòng thẻ kho, cũ nhất ở trên.</summary>
    public List<StockCardRow> Rows { get; init; } = new();

    public int TotalIn => Rows.Sum(r => r.In);
    public int TotalOut => Rows.Sum(r => r.Out);
}
