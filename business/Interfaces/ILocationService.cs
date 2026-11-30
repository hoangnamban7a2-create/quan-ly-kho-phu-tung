using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Models;

namespace AutoPartsManagement.Services.Interfaces;

public interface ILocationService
{
    /// <summary>Danh sách vị trí kệ (lọc theo mã / khu), kèm số mặt hàng trên từng kệ.</summary>
    Task<List<LocationSummary>> GetAllAsync(string? search = null);

    /// <summary>Vị trí kệ kèm các phụ tùng đang để ở đó.</summary>
    Task<WarehouseLocation?> GetByIdAsync(int id);

    Task<ServiceResult> CreateAsync(WarehouseLocation location);
    Task<ServiceResult> UpdateAsync(WarehouseLocation location);

    /// <summary>Xóa vị trí. Không cho xóa khi kệ còn phụ tùng.</summary>
    Task<ServiceResult> DeleteAsync(int id);

    /// <summary>Xếp phụ tùng vào kệ (locationId = null: bỏ khỏi kệ).</summary>
    Task<ServiceResult> AssignAsync(int productId, int? locationId);

    /// <summary>Số phụ tùng đang kinh doanh chưa được xếp kệ.</summary>
    Task<int> CountUnassignedAsync();

    /// <summary>Phụ tùng đang kinh doanh chưa được xếp kệ.</summary>
    Task<List<Product>> GetUnassignedAsync();
}
