using System.ComponentModel.DataAnnotations;
using AutoPartsManagement.Data.Models.Enums;

namespace AutoPartsManagement.Data.Models;

/// <summary>
/// Phiếu xuất kho: xuất hàng ra khỏi kho ngoài đơn bán online
/// (bán tại quầy, xuất cho xưởng sửa chữa, đổi bảo hành, hàng hỏng, trả nhà cung cấp...).
/// Quy trình: Chờ xuất -> Đã xuất (trừ tồn kho). Phiếu chưa xuất có thể hủy.
/// </summary>
public class StockExport
{
    public int Id { get; set; }

    public ExportReason Reason { get; set; } = ExportReason.CounterSale;

    /// <summary>Người / bộ phận nhận hàng (vd "Xưởng sửa chữa", "Anh Minh - 0909...").</summary>
    [StringLength(150)]
    public string? Receiver { get; set; }

    public DateTime ExportDate { get; set; } = DateTime.Now;

    /// <summary>Tổng giá trị hàng xuất, tính theo giá bán tại thời điểm lập phiếu.</summary>
    public decimal TotalAmount { get; set; }

    public ExportStatus Status { get; set; } = ExportStatus.Pending;

    [StringLength(500)]
    public string? Notes { get; set; }

    /// <summary>Thời điểm thực xuất (trừ tồn kho). Null = chưa xuất.</summary>
    public DateTime? CompletedAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<StockExportDetail> Details { get; set; } = new List<StockExportDetail>();
}
