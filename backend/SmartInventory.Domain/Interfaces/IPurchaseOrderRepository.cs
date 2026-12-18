using SmartInventory.Domain.Entities;

namespace SmartInventory.Domain.Interfaces;

public interface IPurchaseOrderRepository : IGenericRepository<PurchaseOrder>
{
    Task<PurchaseOrder?> GetWithItemsAsync(int id);
    Task<string> GetNextOrderNumberAsync();
}
