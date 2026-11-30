using AutoPartsManagement.Data.Context;
using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;

namespace AutoPartsManagement.Services.Common;

/// <summary>
/// Ghi thẻ kho: mỗi lần tồn kho của một phụ tùng thay đổi thì thêm một dòng <see cref="StockMovement"/>.
/// Gọi SAU khi đã cộng / trừ <see cref="Product.Stock"/>, để lưu đúng tồn kho sau thay đổi.
/// Dòng thẻ kho được lưu cùng lúc với thay đổi tồn kho (cùng một lần SaveChanges).
/// </summary>
public static class StockLedger
{
    public static void Record(ApplicationDbContext db, Product product, int change, StockMovementType type,
        int? referenceId, string? note = null)
    {
        if (change == 0) return;
        db.StockMovements.Add(new StockMovement
        {
            ProductId = product.Id,
            Type = type,
            Change = change,
            StockAfter = product.Stock,
            ReferenceId = referenceId,
            Note = note,
            CreatedAt = DateTime.Now
        });
    }
}
