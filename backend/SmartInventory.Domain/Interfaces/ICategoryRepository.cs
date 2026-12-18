using SmartInventory.Domain.Entities;

namespace SmartInventory.Domain.Interfaces;

public interface ICategoryRepository : IGenericRepository<Category>
{
    Task<bool> ExistsAsync(string name);
}
