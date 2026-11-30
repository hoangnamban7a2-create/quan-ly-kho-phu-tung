using AutoPartsManagement.Services.Models;

namespace AutoPartsManagement.Services.Interfaces;

public interface IStockCardService
{
    /// <summary>Thẻ kho của một phụ tùng: lịch sử nhập, xuất, bán, hoàn kho. Null nếu không có phụ tùng.</summary>
    Task<StockCard?> GetAsync(int productId);
}
