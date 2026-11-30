using System.ComponentModel.DataAnnotations;
using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Models;

namespace AutoPartsManagement.Web.Models;

/// <summary>Form tạo phiếu xuất kho.</summary>
public class ExportCreateViewModel
{
    [Display(Name = "Lý do xuất")]
    public ExportReason Reason { get; set; } = ExportReason.CounterSale;

    [StringLength(150, ErrorMessage = "Người nhận tối đa {1} ký tự.")]
    [Display(Name = "Người / bộ phận nhận")]
    public string? Receiver { get; set; }

    [StringLength(500, ErrorMessage = "Ghi chú tối đa {1} ký tự.")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    /// <summary>Xuất ngay: trừ tồn kho luôn khi lưu phiếu.</summary>
    public bool ExportNow { get; set; } = true;

    public List<ExportLine> Lines { get; set; } = new();

    // --- Dữ liệu cho form ---
    public List<Product> Products { get; set; } = new();
}
