using AutoMapper;
using SmartInventory.Application.DTOs.PurchaseOrder;
using SmartInventory.Application.DTOs.Stock;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;

namespace SmartInventory.Application.Services;

public class PurchaseOrderService : IPurchaseOrderService
{
    private readonly IPurchaseOrderRepository _poRepository;
    private readonly IStockService _stockService;
    private readonly IMapper _mapper;

    public PurchaseOrderService(IPurchaseOrderRepository poRepository, IStockService stockService, IMapper mapper)
    {
        _poRepository = poRepository;
        _stockService = stockService;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PurchaseOrderDto>> GetAllAsync()
    {
        var pos = await _poRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<PurchaseOrderDto>>(pos);
    }

    public async Task<PurchaseOrderDto?> GetByIdAsync(int id)
    {
        var po = await _poRepository.GetWithItemsAsync(id);
        return _mapper.Map<PurchaseOrderDto>(po);
    }

    public async Task<PurchaseOrderDto> CreateAsync(CreatePurchaseOrderDto createDto)
    {
        var po = _mapper.Map<PurchaseOrder>(createDto);
        po.OrderNumber = await _poRepository.GetNextOrderNumberAsync();
        po.OrderDate = DateTime.UtcNow;
        po.Status = PurchaseOrderStatus.Draft;
        po.TotalAmount = po.Items.Sum(i => i.TotalPrice);

        await _poRepository.AddAsync(po);
        await _poRepository.SaveChangesAsync();

        return _mapper.Map<PurchaseOrderDto>(po);
    }

    public async Task UpdateStatusAsync(UpdatePurchaseOrderStatusDto statusDto, string userId)
    {
        var po = await _poRepository.GetWithItemsAsync(statusDto.Id);
        if (po == null) throw new Exception("Purchase Order not found.");

        if (po.Status == PurchaseOrderStatus.Received)
            throw new Exception("Cannot change status of a received order.");

        if (statusDto.Status == PurchaseOrderStatus.Received)
        {
            // Process receiving: update stock for each item
            foreach (var item in po.Items)
            {
                var stockOperation = new StockOperationDto
                {
                    ProductId = item.ProductId,
                    WarehouseId = po.WarehouseId,
                    Quantity = item.Quantity,
                    Reason = $"Purchase Order {po.OrderNumber} received"
                };
                await _stockService.StockInAsync(stockOperation, userId);
            }
        }

        po.Status = statusDto.Status;
        _poRepository.Update(po);
        await _poRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var po = await _poRepository.GetByIdAsync(id);
        if (po == null) throw new Exception("Purchase Order not found.");
        if (po.Status != PurchaseOrderStatus.Draft && po.Status != PurchaseOrderStatus.Cancelled)
            throw new Exception("Only draft or cancelled orders can be deleted.");

        _poRepository.Delete(po);
        await _poRepository.SaveChangesAsync();
    }
}
