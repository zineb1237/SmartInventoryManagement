using SmartInventory.Application.DTOs.Warehouse;

namespace SmartInventory.Application.Interfaces;

public interface IWarehouseService
{
    Task<IEnumerable<WarehouseDto>> GetAllAsync();
    Task<WarehouseDto?> GetByIdAsync(int id);
    Task<WarehouseDto> CreateAsync(CreateWarehouseDto warehouseDto);
    Task UpdateAsync(UpdateWarehouseDto warehouseDto);
    Task DeleteAsync(int id);
    Task<IEnumerable<WarehouseStockDto>> GetStockAsync(int warehouseId);
}
