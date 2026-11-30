namespace AutoPartsManagement.Data.Models.Enums;

/// <summary>Loại thay đổi tồn kho (một dòng trong thẻ kho).</summary>
public enum StockMovementType
{
    Opening = 0,       // Tồn ban đầu khi thêm phụ tùng
    Import = 1,        // Nhập kho theo phiếu nhập
    Export = 2,        // Xuất kho theo phiếu xuất
    Sale = 3,          // Bán qua đơn hàng (web / chat / Zalo / app)
    SaleCancelled = 4  // Hoàn kho khi đơn bị hủy
}
