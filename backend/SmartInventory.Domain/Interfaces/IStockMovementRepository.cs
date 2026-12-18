using SmartInventory.Domain.Entities;

namespace SmartInventory.Domain.Interfaces;

public interface IStockMovementRepository : IGenericRepository<StockMovement>
{
    Task<IEnumerable<StockMovement>> GetByProductAsync(int productId);
    Task<IEnumerable<StockMovement>> GetByWarehouseAsync(int warehouseId);
}
