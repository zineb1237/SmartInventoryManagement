using AutoMapper;
using SmartInventory.Application.DTOs.Supplier;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;

namespace SmartInventory.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ISupplierRepository _supplierRepository;
    private readonly IMapper _mapper;

    public SupplierService(ISupplierRepository supplierRepository, IMapper mapper)
    {
        _supplierRepository = supplierRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SupplierDto>> GetAllAsync()
    {
        var suppliers = await _supplierRepository.GetAllAsync();
        return _mapper.Map<IEnumerable<SupplierDto>>(suppliers);
    }

    public async Task<SupplierDto?> GetByIdAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        return _mapper.Map<SupplierDto>(supplier);
    }

    public async Task<SupplierDto> CreateAsync(CreateSupplierDto supplierDto)
    {
        if (await _supplierRepository.ExistsAsync(supplierDto.Name))
            throw new Exception("Supplier already exists.");

        var supplier = _mapper.Map<Supplier>(supplierDto);
        await _supplierRepository.AddAsync(supplier);
        await _supplierRepository.SaveChangesAsync();

        return _mapper.Map<SupplierDto>(supplier);
    }

    public async Task UpdateAsync(UpdateSupplierDto supplierDto)
    {
        var supplier = await _supplierRepository.GetByIdAsync(supplierDto.Id);
        if (supplier == null) throw new Exception("Supplier not found.");

        _mapper.Map(supplierDto, supplier);
        _supplierRepository.Update(supplier);
        await _supplierRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var supplier = await _supplierRepository.GetByIdAsync(id);
        if (supplier == null) throw new Exception("Supplier not found.");

        _supplierRepository.Delete(supplier);
        await _supplierRepository.SaveChangesAsync();
    }
}
