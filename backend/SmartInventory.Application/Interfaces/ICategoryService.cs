using SmartInventory.Application.DTOs.Category;

namespace SmartInventory.Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(CreateCategoryDto categoryDto);
    Task UpdateAsync(UpdateCategoryDto categoryDto);
    Task DeleteAsync(int id);
}
