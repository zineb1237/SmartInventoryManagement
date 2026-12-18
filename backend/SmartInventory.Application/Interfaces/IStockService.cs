using SmartInventory.Application.DTOs.Stock;

namespace SmartInventory.Application.Interfaces;

public interface IStockService
{
    Task StockInAsync(StockOperationDto operationDto, string userId);
    Task StockOutAsync(StockOperationDto operationDto, string userId);
    Task TransferAsync(StockOperationDto operationDto, string userId);
    Task AdjustAsync(StockOperationDto operationDto, string userId);
    Task<IEnumerable<StockMovementDto>> GetMovementsByProductAsync(int productId);
    Task<IEnumerable<StockMovementDto>> GetMovementsByWarehouseAsync(int warehouseId);
}
