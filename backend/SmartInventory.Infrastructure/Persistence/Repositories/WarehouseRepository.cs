using Microsoft.EntityFrameworkCore;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;
using SmartInventory.Infrastructure.Persistence;

namespace SmartInventory.Infrastructure.Persistence.Repositories;

public class WarehouseRepository : GenericRepository<Warehouse>, IWarehouseRepository
{
    public WarehouseRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<bool> ExistsAsync(string name)
    {
        return await _dbSet.AnyAsync(w => w.Name == name && !w.IsDeleted);
    }

    public async Task<IEnumerable<WarehouseStock>> GetStockByWarehouseAsync(int warehouseId)
    {
        return await _context.WarehouseStocks
            .Include(ws => ws.Product)
            .Where(ws => ws.WarehouseId == warehouseId)
            .ToListAsync();
    }
}
