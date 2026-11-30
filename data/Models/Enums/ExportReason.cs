namespace AutoPartsManagement.Data.Models.Enums;

/// <summary>Lý do xuất kho.</summary>
public enum ExportReason
{
    CounterSale = 0,     // Bán tại quầy
    Workshop = 1,        // Xuất cho xưởng sửa chữa
    Warranty = 2,        // Đổi bảo hành cho khách
    Damaged = 3,         // Hàng hỏng / hủy
    ReturnSupplier = 4,  // Trả nhà cung cấp
    Other = 5            // Khác
}
