using System.ComponentModel.DataAnnotations;

namespace AutoPartsManagement.Data.Models;

/// <summary>
/// Vị trí kệ trong kho (vd "A-01-2" = Khu A, kệ 01, tầng 2). Mỗi phụ tùng được gán vào một vị trí
/// để nhân viên biết lấy hàng ở đâu và kiểm kê theo từng kệ.
/// </summary>
public class WarehouseLocation
{
    public int Id { get; set; }

    /// <summary>Mã vị trí, duy nhất, in trên nhãn kệ (vd A-01-2).</summary>
    [Required(ErrorMessage = "Mã vị trí là bắt buộc")]
    [StringLength(20, ErrorMessage = "Mã vị trí tối đa {1} ký tự")]
    [Display(Name = "Mã vị trí")]
    public string Code { get; set; } = string.Empty;

    /// <summary>Khu / dãy trong kho (vd "Khu A - Phanh, treo").</summary>
    [Required(ErrorMessage = "Khu / dãy là bắt buộc")]
    [StringLength(100, ErrorMessage = "Khu / dãy tối đa {1} ký tự")]
    [Display(Name = "Khu / dãy")]
    public string Zone { get; set; } = string.Empty;

    [StringLength(20, ErrorMessage = "Kệ tối đa {1} ký tự")]
    [Display(Name = "Kệ")]
    public string? Shelf { get; set; }

    [Range(1, 20, ErrorMessage = "Tầng từ {1} đến {2}")]
    [Display(Name = "Tầng")]
    public int? Level { get; set; }

    [StringLength(300, ErrorMessage = "Ghi chú tối đa {1} ký tự")]
    [Display(Name = "Ghi chú")]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
