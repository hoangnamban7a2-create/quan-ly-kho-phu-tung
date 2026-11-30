using AutoPartsManagement.Data.Context;
using AutoPartsManagement.Services.Interfaces;
using AutoPartsManagement.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsManagement.Services.Implementations;

/// <summary>
/// Thẻ kho: lịch sử tăng / giảm tồn kho của từng phụ tùng (nhập, xuất, bán, hoàn kho khi hủy đơn).
/// </summary>
public class StockCardService : IStockCardService
{
    private readonly ApplicationDbContext _db;

    public StockCardService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<StockCard?> GetAsync(int productId)
    {
        var product = await _db.Products
            .AsNoTracking()
            .Include(p => p.Brand)
            .Include(p => p.Location)
            .FirstOrDefaultAsync(p => p.Id == productId);
        if (product == null) return null;

        var movements = await _db.StockMovements
            .AsNoTracking()
            .Where(m => m.ProductId == productId)
            .OrderBy(m => m.CreatedAt).ThenBy(m => m.Id)
            .ToListAsync();

        var rows = movements
            .Select(m => new StockCardRow(m.CreatedAt, m.Type, m.ReferenceId,
                In: m.Change > 0 ? m.Change : 0,
                Out: m.Change < 0 ? -m.Change : 0,
                m.StockAfter, m.Note))
            .ToList();

        // Hàng đã có từ trước khi có thẻ kho (dữ liệu mẫu, dữ liệu cũ)
        var opening = movements.Count > 0 ? movements[0].StockAfter - movements[0].Change : product.Stock;

        return new StockCard { Product = product, OpeningStock = opening, Rows = rows };
    }
}
