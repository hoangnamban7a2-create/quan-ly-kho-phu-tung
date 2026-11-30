namespace AutoPartsManagement.Data.Models.Enums;

/// <summary>Trạng thái phiếu xuất kho.</summary>
public enum ExportStatus
{
    Pending = 0,     // Chờ xuất
    Completed = 1,   // Đã xuất (đã trừ tồn kho)
    Cancelled = 2    // Đã hủy
}
