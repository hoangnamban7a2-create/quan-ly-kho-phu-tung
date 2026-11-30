using AutoPartsManagement.Data.Context;
using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Interfaces;
using AutoPartsManagement.Services.Models;
using Microsoft.EntityFrameworkCore;

namespace AutoPartsManagement.Services.Implementations;

/// <summary>
/// Quản lý vị trí kệ trong kho và xếp phụ tùng vào kệ.
/// </summary>
public class LocationService : ILocationService
{
    private readonly ApplicationDbContext _db;

    public LocationService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<List<LocationSummary>> GetAllAsync(string? search = null)
    {
        IQueryable<WarehouseLocation> query = _db.WarehouseLocations.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(l => l.Code.Contains(s) || l.Zone.Contains(s) || (l.Notes != null && l.Notes.Contains(s)));
        }

        var rows = await query
            .OrderBy(l => l.Code)
            .Select(l => new
            {
                Location = l,
                Count = l.Products.Count(p => p.IsActive),
                Quantity = l.Products.Where(p => p.IsActive).Sum(p => (int?)p.Stock) ?? 0
            })
            .ToListAsync();
        return rows.Select(r => new LocationSummary(r.Location, r.Count, r.Quantity)).ToList();
    }

    public Task<WarehouseLocation?> GetByIdAsync(int id) =>
        _db.WarehouseLocations
            .AsNoTracking()
            .Include(l => l.Products).ThenInclude(p => p.Brand)
            .Include(l => l.Products).ThenInclude(p => p.Category)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<ServiceResult> CreateAsync(WarehouseLocation location)
    {
        Normalize(location);
        var check = await ValidateAsync(location);
        if (!check.Succeeded) return check;

        location.Id = 0;
        location.CreatedAt = DateTime.Now;
        _db.WarehouseLocations.Add(location);
        await _db.SaveChangesAsync();
        return ServiceResult.Success($"Đã thêm vị trí {location.Code}.");
    }

    public async Task<ServiceResult> UpdateAsync(WarehouseLocation location)
    {
        var entity = await _db.WarehouseLocations.FindAsync(location.Id);
        if (entity == null) return ServiceResult.Failure("Không tìm thấy vị trí kệ.");

        Normalize(location);
        var check = await ValidateAsync(location);
        if (!check.Succeeded) return check;

        entity.Code = location.Code;
        entity.Zone = location.Zone;
        entity.Shelf = location.Shelf;
        entity.Level = location.Level;
        entity.Notes = location.Notes;
        await _db.SaveChangesAsync();
        return ServiceResult.Success($"Đã cập nhật vị trí {entity.Code}.");
    }

    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var entity = await _db.WarehouseLocations.FindAsync(id);
        if (entity == null) return ServiceResult.Failure("Không tìm thấy vị trí kệ.");

        var count = await _db.Products.CountAsync(p => p.LocationId == id);
        if (count > 0)
            return ServiceResult.Failure($"Kệ {entity.Code} đang có {count} phụ tùng. Hãy chuyển phụ tùng sang kệ khác trước khi xóa.");

        _db.WarehouseLocations.Remove(entity);
        await _db.SaveChangesAsync();
        return ServiceResult.Success($"Đã xóa vị trí {entity.Code}.");
    }

    public async Task<ServiceResult> AssignAsync(int productId, int? locationId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product == null) return ServiceResult.Failure("Không tìm thấy phụ tùng.");

        string? code = null;
        if (locationId.HasValue)
        {
            code = await _db.WarehouseLocations.Where(l => l.Id == locationId.Value).Select(l => l.Code).FirstOrDefaultAsync();
            if (code == null) return ServiceResult.Failure("Không tìm thấy vị trí kệ.");
        }

        product.LocationId = locationId;
        product.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        return ServiceResult.Success(code == null
            ? $"Đã bỏ \"{product.Name}\" khỏi kệ."
            : $"Đã xếp \"{product.Name}\" vào kệ {code}.");
    }

    public Task<int> CountUnassignedAsync() =>
        _db.Products.CountAsync(p => p.IsActive && p.LocationId == null);

    public Task<List<Product>> GetUnassignedAsync() =>
        _db.Products
            .AsNoTracking()
            .Where(p => p.IsActive && p.LocationId == null)
            .OrderBy(p => p.Name)
            .ToListAsync();

    private static void Normalize(WarehouseLocation l)
    {
        l.Code = (l.Code ?? string.Empty).Trim().ToUpperInvariant();
        l.Zone = (l.Zone ?? string.Empty).Trim();
        l.Shelf = string.IsNullOrWhiteSpace(l.Shelf) ? null : l.Shelf.Trim().ToUpperInvariant();
        l.Notes = string.IsNullOrWhiteSpace(l.Notes) ? null : l.Notes.Trim();
    }

    private async Task<ServiceResult> ValidateAsync(WarehouseLocation l)
    {
        if (string.IsNullOrEmpty(l.Code))
            return ServiceResult.Failure("Mã vị trí là bắt buộc.", nameof(WarehouseLocation.Code));
        if (string.IsNullOrEmpty(l.Zone))
            return ServiceResult.Failure("Khu / dãy là bắt buộc.", nameof(WarehouseLocation.Zone));
        if (await _db.WarehouseLocations.AnyAsync(x => x.Code == l.Code && x.Id != l.Id))
            return ServiceResult.Failure($"Mã vị trí {l.Code} đã tồn tại.", nameof(WarehouseLocation.Code));
        return ServiceResult.Success();
    }
}
