using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Implementations;

namespace AutoPartsManagement.Web.Helpers;

/// <summary>Hiển thị phiếu xuất kho, lý do xuất và dòng thẻ kho bằng tiếng Việt.</summary>
public static class WarehouseUi
{
    public static string Code(int exportId) => ExportService.Code(exportId);

    public static string Label(ExportStatus s) => s switch
    {
        ExportStatus.Pending => "Chờ xuất",
        ExportStatus.Completed => "Đã xuất",
        ExportStatus.Cancelled => "Đã hủy",
        _ => s.ToString()
    };

    public static string Badge(ExportStatus s) => s switch
    {
        ExportStatus.Pending => "bg-warning text-dark",
        ExportStatus.Completed => "bg-success",
        ExportStatus.Cancelled => "bg-secondary",
        _ => "bg-light text-dark"
    };

    public static string Label(ExportReason r) => ExportService.ReasonText(r);

    public static string Label(StockMovementType t) => t switch
    {
        StockMovementType.Opening => "Tồn ban đầu",
        StockMovementType.Import => "Nhập kho",
        StockMovementType.Export => "Xuất kho",
        StockMovementType.Sale => "Bán hàng",
        StockMovementType.SaleCancelled => "Hoàn kho (hủy đơn)",
        _ => t.ToString()
    };

    public static string Badge(StockMovementType t) => t switch
    {
        StockMovementType.Opening => "bg-secondary",
        StockMovementType.Import => "bg-success",
        StockMovementType.Export => "bg-warning text-dark",
        StockMovementType.Sale => "bg-primary",
        StockMovementType.SaleCancelled => "bg-info text-dark",
        _ => "bg-light text-dark"
    };

    /// <summary>Mã chứng từ của một dòng thẻ kho (PN-0003, PX-0001, đơn #12...). Null nếu không có chứng từ.</summary>
    public static string? ReferenceText(StockMovementType t, int? id) => id is not int v ? null : t switch
    {
        StockMovementType.Import => $"PN-{v:D4}",
        StockMovementType.Export => ExportService.Code(v),
        StockMovementType.Sale or StockMovementType.SaleCancelled => $"Đơn #{v}",
        _ => null
    };

    /// <summary>Trang chi tiết chứng từ của một dòng thẻ kho. Null nếu không có.</summary>
    public static string? ReferenceUrl(StockMovementType t, int? id) => id is not int v ? null : t switch
    {
        StockMovementType.Import => $"/Imports/Detail/{v}",
        StockMovementType.Export => $"/Exports/Detail/{v}",
        StockMovementType.Sale or StockMovementType.SaleCancelled => $"/Orders/Detail/{v}",
        _ => null
    };
}
