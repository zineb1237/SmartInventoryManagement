using SmartInventory.Domain.Entities;

namespace SmartInventory.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Product>
{
    Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
    Task<bool> SkuExistsAsync(string sku);
}
