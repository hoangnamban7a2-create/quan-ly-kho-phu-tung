using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Common;
using AutoPartsManagement.Services.Interfaces;
using AutoPartsManagement.Services.Models;
using AutoPartsManagement.Web.Identity;
using AutoPartsManagement.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AutoPartsManagement.Web.Controllers;

/// <summary>
/// Xuất kho (chỉ Admin): lập phiếu xuất ngoài đơn bán online (bán tại quầy, xưởng, bảo hành, hàng hỏng, trả NCC),
/// xác nhận xuất (kiểm tra đủ tồn, trừ kho), hủy phiếu chưa xuất.
/// </summary>
[Authorize(Roles = AppRoles.Admin)]
public class ExportsController : Controller
{
    private const int PageSize = 15;

    private readonly IExportService _exports;
    private readonly IProductService _products;

    public ExportsController(IExportService exports, IProductService products)
    {
        _exports = exports;
        _products = products;
    }

    // GET: /Exports?status=&reason=&page=
    public async Task<IActionResult> Index(ExportStatus? status, ExportReason? reason, int page = 1)
    {
        ViewData["Status"] = status;
        ViewData["Reason"] = reason;
        ViewData["Counts"] = await _exports.CountByStatusAsync();
        return View(await _exports.GetPagedAsync(status, reason, page, PageSize));
    }

    // GET: /Exports/Create?productId=5
    public async Task<IActionResult> Create(int? productId)
    {
        var vm = await BuildFormAsync(new ExportCreateViewModel());
        if (productId.HasValue && vm.Products.Any(p => p.Id == productId.Value))
            vm.Lines.Add(new ExportLine { ProductId = productId.Value, Quantity = 1 });
        if (vm.Lines.Count == 0)
            vm.Lines.Add(new ExportLine { Quantity = 1 });
        return View(vm);
    }

    // POST: /Exports/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ExportCreateViewModel vm)
    {
        vm.Lines = vm.Lines.Where(l => l.ProductId > 0).ToList();
        if (vm.Lines.Count == 0)
            ModelState.AddModelError(string.Empty, "Phiếu xuất phải có ít nhất 1 sản phẩm.");

        if (!ModelState.IsValid)
            return View(await BuildFormAsync(vm));

        var (result, id) = await _exports.CreateAsync(vm.Reason, vm.Receiver, vm.Notes, vm.Lines, vm.ExportNow);
        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.Field ?? string.Empty, result.Message!);
            return View(await BuildFormAsync(vm));
        }

        TempData["Success"] = result.Message;
        return RedirectToAction(nameof(Detail), new { id });
    }

    // GET: /Exports/Detail/5
    public async Task<IActionResult> Detail(int id)
    {
        var export = await _exports.GetByIdAsync(id);
        if (export == null) return NotFound();
        return View(export);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id) => Done(await _exports.CompleteAsync(id), id);

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id) => Done(await _exports.CancelAsync(id), id);

    private IActionResult Done(ServiceResult result, int id)
    {
        TempData[result.Succeeded ? "Success" : "Error"] = result.Message;
        return RedirectToAction(nameof(Detail), new { id });
    }

    private async Task<ExportCreateViewModel> BuildFormAsync(ExportCreateViewModel vm)
    {
        var all = await _products.GetPagedAsync(new ProductFilter { PageSize = QueryableExtensions.MaxPageSize, SortBy = null });
        vm.Products = all.Items.ToList();
        return vm;
    }
}
