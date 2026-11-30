using System.ComponentModel.DataAnnotations;

namespace AutoPartsManagement.Data.Models;

/// <summary>Một dòng phụ tùng trong phiếu xuất kho.</summary>
public class StockExportDetail
{
    public int Id { get; set; }

    public int StockExportId { get; set; }

    public int ProductId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public int Quantity { get; set; }

    /// <summary>Đơn giá (giá bán lúc lập phiếu) để tính giá trị hàng xuất.</summary>
    public decimal UnitPrice { get; set; }

    public virtual StockExport? StockExport { get; set; }
    public virtual Product? Product { get; set; }
}
