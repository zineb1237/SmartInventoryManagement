using SmartInventory.Domain.Entities;

namespace SmartInventory.Domain.Interfaces;

public interface IWarehouseRepository : IGenericRepository<Warehouse>
{
    Task<bool> ExistsAsync(string name);
    Task<IEnumerable<WarehouseStock>> GetStockByWarehouseAsync(int warehouseId);
}
