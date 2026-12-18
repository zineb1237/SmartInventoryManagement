using Microsoft.EntityFrameworkCore;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;
using SmartInventory.Infrastructure.Persistence;

namespace SmartInventory.Infrastructure.Persistence.Repositories;

public class StockMovementRepository : GenericRepository<StockMovement>, IStockMovementRepository
{
    public StockMovementRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<StockMovement>> GetByProductAsync(int productId)
    {
        return await _dbSet.Where(sm => sm.ProductId == productId).OrderByDescending(sm => sm.CreatedAt).ToListAsync();
    }

    public async Task<IEnumerable<StockMovement>> GetByWarehouseAsync(int warehouseId)
    {
        return await _dbSet.Where(sm => sm.WarehouseId == warehouseId || sm.ToWarehouseId == warehouseId)
            .OrderByDescending(sm => sm.CreatedAt).ToListAsync();
    }
}
