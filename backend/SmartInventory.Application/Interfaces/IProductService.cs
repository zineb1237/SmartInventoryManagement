using SmartInventory.Application.DTOs.Product;

namespace SmartInventory.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId);
    Task<ProductDto> CreateAsync(CreateProductDto productDto);
    Task UpdateAsync(UpdateProductDto productDto);
    Task DeleteAsync(int id);
}
