using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Interfaces;
using AutoPartsManagement.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoPartsManagement.Web.Controllers;

/// <summary>
/// Vị trí kệ kho (chỉ Admin): thêm / sửa / xóa vị trí, xem phụ tùng trên từng kệ, xếp phụ tùng vào kệ.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class LocationsController : Controller
{
    private readonly ILocationService _locations;

    public LocationsController(ILocationService locations)
    {
        _locations = locations;
    }

    // GET: /Locations?search=
    public async Task<IActionResult> Index(string? search)
    {
        ViewData["Search"] = search;
        ViewData["Unassigned"] = await _locations.CountUnassignedAsync();
        return View(await _locations.GetAllAsync(search));
    }

    // GET: /Locations/Detail/5
    public async Task<IActionResult> Detail(int id)
    {
        var location = await _locations.GetByIdAsync(id);
        if (location == null) return NotFound();
        ViewData["Unassigned"] = await _locations.GetUnassignedAsync();
        return View(location);
    }

    // GET: /Locations/Create
    public IActionResult Create() => View(new WarehouseLocation { Level = 1 });

    // POST: /Locations/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Code,Zone,Shelf,Level,Notes")] WarehouseLocation location)
    {
        if (!ModelState.IsValid) return View(location);

        var result = await _locations.CreateAsync(location);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message!);
            return View(location);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Index));
    }

    // GET: /Locations/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var location = await _locations.GetByIdAsync(id);
        if (location == null) return NotFound();
        return View(location);
    }

    // POST: /Locations/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Code,Zone,Shelf,Level,Notes")] WarehouseLocation location)
    {
        if (id != location.Id) return BadRequest();
        if (!ModelState.IsValid) return View(location);

        var result = await _locations.UpdateAsync(location);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message!);
            return View(location);
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Detail), new { id });
    }

    // POST: /Locations/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _locations.DeleteAsync(id);
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return result.Succeeded ? RedirectToAction(nameof(Index)) : RedirectToAction(nameof(Detail), new { id });
    }

    // POST: /Locations/Assign   (form: productId, locationId) -> xếp phụ tùng vào kệ đang xem
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Assign(int productId, int locationId)
    {
        Show(await _locations.AssignAsync(productId, locationId));
        return RedirectToAction(nameof(Detail), new { id = locationId });
    }

    // POST: /Locations/Unassign   (form: productId, locationId) -> bỏ phụ tùng khỏi kệ
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Unassign(int productId, int locationId)
    {
        Show(await _locations.AssignAsync(productId, null));
        return RedirectToAction(nameof(Detail), new { id = locationId });
    }

    private void Show(ServiceResult result) =>
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
}
