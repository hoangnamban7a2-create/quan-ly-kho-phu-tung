using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Models;

namespace AutoPartsManagement.Services.Interfaces;

public interface IExportService
{
    Task<PagedResult<StockExport>> GetPagedAsync(ExportStatus? status, ExportReason? reason, int page, int pageSize);
    Task<StockExport?> GetByIdAsync(int id);
    Task<Dictionary<ExportStatus, int>> CountByStatusAsync();

    /// <summary>
    /// Tạo phiếu xuất (trạng thái Chờ xuất). exportNow = true: xuất luôn, trừ tồn kho ngay.
    /// </summary>
    Task<(ServiceResult Result, int ExportId)> CreateAsync(ExportReason reason, string? receiver, string? notes,
        IReadOnlyList<ExportLine> lines, bool exportNow);

    /// <summary>Xác nhận đã xuất hàng: kiểm tra đủ tồn rồi trừ kho. Chỉ làm được 1 lần.</summary>
    Task<ServiceResult> CompleteAsync(int id);

    /// <summary>Hủy phiếu chưa xuất.</summary>
    Task<ServiceResult> CancelAsync(int id);
}
