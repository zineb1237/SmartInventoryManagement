using AutoMapper;
using SmartInventory.Application.DTOs.Warehouse;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;

namespace SmartInventory.Application.Services;

public class WarehouseService : IWarehouseService
{
    private readonly IWarehouseRepository _warehouseRepository;
    private readonly IMapper _mapper;

    public WarehouseService(IWarehouseRepository warehouseRepository, IMapper mapper)
    {
        _warehouseRepository = warehouseRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<WarehouseDto>> GetAllAsync()
    {
        var warehouses = await _warehouseRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<WarehouseDto>>(warehouses);
    }

    public async Task<WarehouseDto?> GetByIdAsync(int id)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        return _mapper.Map<WarehouseDto>(warehouse);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseDto warehouseDto)
    {
        if (await _warehouseRepository.ExistsAsync(warehouseDto.Name))
            throw new Exception("Warehouse already exists.");

        var warehouse = _mapper.Map<Warehouse>(warehouseDto);
        await _warehouseRepository.AddAsync(warehouse);
        await _warehouseRepository.SaveChangesAsync();

        return _mapper.Map<WarehouseDto>(warehouse);
    }

    public async Task UpdateAsync(UpdateWarehouseDto warehouseDto)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(warehouseDto.Id);
        if (warehouse == null) throw new Exception("Warehouse not found.");

        _mapper.Map(warehouseDto, warehouse);
        _warehouseRepository.Update(warehouse);
        await _warehouseRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var warehouse = await _warehouseRepository.GetByIdAsync(id);
        if (warehouse == null) throw new Exception("Warehouse not found.");

        _warehouseRepository.Delete(warehouse);
        await _warehouseRepository.SaveChangesAsync();
    }

    public async Task<IEnumerable<WarehouseStockDto>> GetStockAsync(int warehouseId)
    {
        var stock = await _warehouseRepository.GetStockByWarehouseAsync(warehouseId);
        return _mapper.Map<IEnumerable<WarehouseStockDto>>(stock);
    }
}
