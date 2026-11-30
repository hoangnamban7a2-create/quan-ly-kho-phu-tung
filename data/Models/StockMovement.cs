using System.ComponentModel.DataAnnotations;
using AutoPartsManagement.Data.Models.Enums;

namespace AutoPartsManagement.Data.Models;

/// <summary>
/// Một lần tồn kho thay đổi (dòng của "thẻ kho"): nhập hàng, xuất kho, bán online, hoàn kho khi hủy đơn...
/// Ghi lại số lượng tăng/giảm và tồn kho ngay sau lần thay đổi đó.
/// </summary>
public class StockMovement
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public StockMovementType Type { get; set; }

    /// <summary>Số lượng thay đổi: dương = tăng tồn (nhập), âm = giảm tồn (xuất / bán).</summary>
    public int Change { get; set; }

    /// <summary>Tồn kho sau khi thay đổi.</summary>
    public int StockAfter { get; set; }

    /// <summary>Mã chứng từ gốc: Id phiếu nhập / phiếu xuất / đơn hàng (tùy <see cref="Type"/>).</summary>
    public int? ReferenceId { get; set; }

    [StringLength(300)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public virtual Product? Product { get; set; }
}
