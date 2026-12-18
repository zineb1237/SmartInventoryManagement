using Microsoft.EntityFrameworkCore;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;
using SmartInventory.Infrastructure.Persistence;

namespace SmartInventory.Infrastructure.Persistence.Repositories;

public class PurchaseOrderRepository : GenericRepository<PurchaseOrder>, IPurchaseOrderRepository
{
    public PurchaseOrderRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PurchaseOrder?> GetWithItemsAsync(int id)
    {
        return await _dbSet
            .Include(po => po.Supplier)
            .Include(po => po.Warehouse)
            .Include(po => po.Items)
                .ThenInclude(poi => poi.Product)
            .FirstOrDefaultAsync(po => po.Id == id);
    }

    public async Task<string> GetNextOrderNumberAsync()
    {
        var count = await _dbSet.CountAsync();
        return $"PO-{DateTime.UtcNow:yyyyMMdd}-{(count + 1):D4}";
    }
}
