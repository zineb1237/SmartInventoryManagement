using SmartInventory.Application.DTOs.Supplier;

namespace SmartInventory.Application.Interfaces;

public interface ISupplierService
{
    Task<IEnumerable<SupplierDto>> GetAllAsync();
    Task<SupplierDto?> GetByIdAsync(int id);
    Task<SupplierDto> CreateAsync(CreateSupplierDto supplierDto);
    Task UpdateAsync(UpdateSupplierDto supplierDto);
    Task DeleteAsync(int id);
}
