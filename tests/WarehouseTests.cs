using AutoPartsManagement.Data.Models;
using AutoPartsManagement.Data.Models.Enums;
using AutoPartsManagement.Services.Implementations;
using AutoPartsManagement.Services.Models;

namespace AutoPartsManagement.Tests;

/// <summary>Xuất kho, vị trí kệ và thẻ kho.</summary>
public class WarehouseTests
{
    private static List<ExportLine> Lines(params (int id, int qty)[] items) =>
        items.Select(i => new ExportLine { ProductId = i.id, Quantity = i.qty }).ToList();

    // ===== Phiếu xuất kho =====

    [Fact(DisplayName = "Xuất kho ngay: trừ tồn kho, tính giá trị theo giá bán")]
    public async Task Export_Now_DeductsStock()
    {
        var t = new TestDb();
        var (result, id) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.CounterSale, "Anh Minh", null, Lines((TestDb.OilVios, 3), (TestDb.BrakePad, 1)), exportNow: true);

        Assert.True(result.Succeeded, result.Message);
        Assert.Equal(7, t.StockOf(TestDb.OilVios));
        Assert.Equal(4, t.StockOf(TestDb.BrakePad));

        var export = await new ExportService(t.NewContext()).GetByIdAsync(id);
        Assert.Equal(ExportStatus.Completed, export!.Status);
        Assert.NotNull(export.CompletedAt);
        Assert.Equal(3 * 300_000m + 500_000m, export.TotalAmount);
    }

    [Fact(DisplayName = "Phiếu chờ xuất: chưa trừ kho; xác nhận xuất chỉ trừ đúng 1 lần")]
    public async Task Export_Pending_Then_Complete_DeductsOnce()
    {
        var t = new TestDb();
        var (_, id) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.Workshop, null, null, Lines((TestDb.OilGeneric, 5)), exportNow: false);
        Assert.Equal(20, t.StockOf(TestDb.OilGeneric));

        Assert.True((await new ExportService(t.NewContext()).CompleteAsync(id)).Succeeded);
        Assert.Equal(15, t.StockOf(TestDb.OilGeneric));

        Assert.False((await new ExportService(t.NewContext()).CompleteAsync(id)).Succeeded);
        Assert.Equal(15, t.StockOf(TestDb.OilGeneric));
    }

    [Fact(DisplayName = "Xuất kho: không đủ tồn thì từ chối, tồn kho giữ nguyên")]
    public async Task Export_NotEnoughStock_Fails()
    {
        var t = new TestDb();
        var (result, id) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.CounterSale, null, null, Lines((TestDb.BrakePad, 6)), exportNow: true);

        Assert.False(result.Succeeded);
        Assert.Equal(0, id);
        Assert.Equal(5, t.StockOf(TestDb.BrakePad));
    }

    [Fact(DisplayName = "Xác nhận xuất phiếu chờ: kiểm tra lại tồn tại thời điểm xuất")]
    public async Task Complete_ChecksStockAgain()
    {
        var t = new TestDb();
        var (_, id) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.Warranty, null, null, Lines((TestDb.BrakePad, 4)), exportNow: false);

        // Trong lúc chờ, một phiếu khác đã lấy bớt hàng
        await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.CounterSale, null, null, Lines((TestDb.BrakePad, 3)), exportNow: true);

        Assert.False((await new ExportService(t.NewContext()).CompleteAsync(id)).Succeeded);
        Assert.Equal(2, t.StockOf(TestDb.BrakePad));
    }

    [Fact(DisplayName = "Hủy phiếu: hủy được phiếu chờ xuất, không hủy được phiếu đã xuất")]
    public async Task Cancel_Rules()
    {
        var t = new TestDb();
        var (_, pending) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.Damaged, null, null, Lines((TestDb.OilVios, 1)), exportNow: false);
        var (_, done) = await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.Damaged, null, null, Lines((TestDb.OilVios, 1)), exportNow: true);

        Assert.True((await new ExportService(t.NewContext()).CancelAsync(pending)).Succeeded);
        Assert.False((await new ExportService(t.NewContext()).CancelAsync(done)).Succeeded);
        Assert.Equal(9, t.StockOf(TestDb.OilVios));
    }

    [Fact(DisplayName = "Xuất kho: không cho trùng sản phẩm hoặc số lượng không hợp lệ")]
    public async Task Export_InvalidLines_Fail()
    {
        var t = new TestDb();
        var svc = new ExportService(t.NewContext());

        Assert.False((await svc.CreateAsync(ExportReason.Other, null, null, Lines((TestDb.OilVios, 1), (TestDb.OilVios, 2)), true)).Result.Succeeded);
        Assert.False((await svc.CreateAsync(ExportReason.Other, null, null, Lines((TestDb.OilVios, 0)), true)).Result.Succeeded);
        Assert.False((await svc.CreateAsync(ExportReason.Other, null, null, Lines(), true)).Result.Succeeded);
        Assert.Equal(10, t.StockOf(TestDb.OilVios));
    }

    [Fact(DisplayName = "Xuất kho làm hàng rơi xuống mức sắp hết: báo cho Admin")]
    public async Task Export_LowStock_Notifies()
    {
        var t = new TestDb();
        await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.CounterSale, null, null, Lines((TestDb.OilVios, 6)), exportNow: true);

        using var db = t.NewContext();
        Assert.Contains(db.Notifications, n => n.Type == NotificationTypes.LowStock && n.ProductId == TestDb.OilVios);
    }

    // ===== Thẻ kho =====

    [Fact(DisplayName = "Thẻ kho: ghi đủ nhập, xuất, bán, hoàn kho và khớp tồn hiện tại")]
    public async Task StockCard_RecordsAllMovements()
    {
        var t = new TestDb();

        await new ImportService(t.NewContext()).CreateAsync(TestDb.SupplierId, null,
            new List<ImportLine> { new() { ProductId = TestDb.OilVios, Quantity = 5, UnitPrice = 200_000m } }, receiveNow: true);
        await new ExportService(t.NewContext())
            .CreateAsync(ExportReason.CounterSale, null, null, Lines((TestDb.OilVios, 2)), exportNow: true);
        var (_, orderId) = await new OrderService(t.NewContext()).PlaceOrderAsync("user-1",
            new CheckoutInfo { Name = "Nguyễn Văn A", Phone = "0912345678", Address = "12 Lê Lợi, TP.HCM" },
            new List<CartLine> { new() { ProductId = TestDb.OilVios, Quantity = 4 } });
        await new OrderService(t.NewContext()).UpdateStatusAsync(orderId, OrderStatus.Cancelled);

        var card = await new StockCardService(t.NewContext()).GetAsync(TestDb.OilVios);

        Assert.NotNull(card);
        Assert.Equal(10, card!.OpeningStock);
        Assert.Equal(
            new[] { StockMovementType.Import, StockMovementType.Export, StockMovementType.Sale, StockMovementType.SaleCancelled },
            card.Rows.Select(r => r.Type));
        Assert.Equal(new[] { 15, 13, 9, 13 }, card.Rows.Select(r => r.StockAfter));
        Assert.Equal(9, card.TotalIn);
        Assert.Equal(6, card.TotalOut);
        Assert.Equal(card.OpeningStock + card.TotalIn - card.TotalOut, t.StockOf(TestDb.OilVios));
        Assert.Equal(orderId, card.Rows[2].ReferenceId);
    }

    [Fact(DisplayName = "Thẻ kho: thêm phụ tùng có tồn ban đầu thì ghi dòng Tồn ban đầu")]
    public async Task StockCard_NewProduct_HasOpeningRow()
    {
        var t = new TestDb();
        var product = new Product { Name = "Lọc gió mới", PartNumber = "air-01", CategoryId = 1, BrandId = 1, Price = 150_000m, Stock = 12 };
        Assert.True((await new ProductService(t.NewContext()).CreateAsync(product)).Succeeded);

        var card = await new StockCardService(t.NewContext()).GetAsync(product.Id);

        Assert.Equal(0, card!.OpeningStock);
        var row = Assert.Single(card.Rows);
        Assert.Equal(StockMovementType.Opening, row.Type);
        Assert.Equal(12, row.In);
    }

    // ===== Vị trí kệ =====

    [Fact(DisplayName = "Vị trí kệ: mã được viết hoa và không được trùng")]
    public async Task Location_Code_UniqueAndUppercase()
    {
        var t = new TestDb();
        var first = new WarehouseLocation { Code = " a-01-1 ", Zone = "Khu A" };
        Assert.True((await new LocationService(t.NewContext()).CreateAsync(first)).Succeeded);
        Assert.Equal("A-01-1", first.Code);

        var dup = await new LocationService(t.NewContext()).CreateAsync(new WarehouseLocation { Code = "A-01-1", Zone = "Khu A" });
        Assert.False(dup.Succeeded);
        Assert.Equal(nameof(WarehouseLocation.Code), dup.Field);
    }

    [Fact(DisplayName = "Vị trí kệ: xếp hàng vào kệ, không cho xóa kệ còn hàng")]
    public async Task Location_Assign_And_DeleteRules()
    {
        var t = new TestDb();
        var loc = new WarehouseLocation { Code = "B-02-1", Zone = "Khu B" };
        await new LocationService(t.NewContext()).CreateAsync(loc);

        Assert.True((await new LocationService(t.NewContext()).AssignAsync(TestDb.BrakePad, loc.Id)).Succeeded);

        var summary = Assert.Single(await new LocationService(t.NewContext()).GetAllAsync());
        Assert.Equal(1, summary.ProductCount);
        Assert.Equal(5, summary.TotalQuantity);

        Assert.False((await new LocationService(t.NewContext()).DeleteAsync(loc.Id)).Succeeded);

        Assert.True((await new LocationService(t.NewContext()).AssignAsync(TestDb.BrakePad, null)).Succeeded);
        Assert.True((await new LocationService(t.NewContext()).DeleteAsync(loc.Id)).Succeeded);
    }

    [Fact(DisplayName = "Vị trí kệ: đếm phụ tùng đang kinh doanh chưa xếp kệ")]
    public async Task Location_CountUnassigned()
    {
        var t = new TestDb();
        var loc = new WarehouseLocation { Code = "C-01-1", Zone = "Khu C" };
        await new LocationService(t.NewContext()).CreateAsync(loc);
        await new LocationService(t.NewContext()).AssignAsync(TestDb.OilVios, loc.Id);

        // 3 sản phẩm đang kinh doanh, 1 đã xếp kệ; sản phẩm ngừng kinh doanh không tính
        Assert.Equal(2, await new LocationService(t.NewContext()).CountUnassignedAsync());
    }
}
