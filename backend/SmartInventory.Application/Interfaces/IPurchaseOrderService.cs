using SmartInventory.Application.DTOs.PurchaseOrder;

namespace SmartInventory.Application.Interfaces;

public interface IPurchaseOrderService
{
    Task<IEnumerable<PurchaseOrderDto>> GetAllAsync();
    Task<PurchaseOrderDto?> GetByIdAsync(int id);
    Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderDto createDto);
    Task UpdateStatusAsync(UpdatePurchaseOrderStatusDto statusDto, string userId);
    Task DeleteAsync(int id);
}
