using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmartInventory.Application.Common.Interfaces;
using SmartInventory.Application.DTOs.Stock;
using SmartInventory.Application.Interfaces;
using SmartInventory.Domain.Entities;
using SmartInventory.Domain.Interfaces;

namespace SmartInventory.Application.Services;

public class StockService : IStockService
{
    private readonly IApplicationDbContext _context;
    private readonly IStockMovementRepository _movementRepository;
    private readonly IMapper _mapper;

    public StockService(IApplicationDbContext context, IStockMovementRepository movementRepository, IMapper mapper)
    {
        _context = context;
        _movementRepository = movementRepository;
        _mapper = mapper;
    }

    public async Task StockInAsync(StockOperationDto operationDto, string userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var stock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(ws => ws.ProductId == operationDto.ProductId && ws.WarehouseId == operationDto.WarehouseId);

            if (stock == null)
            {
                stock = new WarehouseStock
                {
                    ProductId = operationDto.ProductId,
                    WarehouseId = operationDto.WarehouseId,
                    Quantity = operationDto.Quantity
                };
                await _context.WarehouseStocks.AddAsync(stock);
            }
            else
            {
                stock.Quantity += operationDto.Quantity;
            }

            var movement = new StockMovement
            {
                ProductId = operationDto.ProductId,
                WarehouseId = operationDto.WarehouseId,
                Quantity = operationDto.Quantity,
                Type = MovementType.StockIn,
                Reason = operationDto.Reason,
                UserId = userId
            };

            await _movementRepository.AddAsync(movement);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task StockOutAsync(StockOperationDto operationDto, string userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var stock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(ws => ws.ProductId == operationDto.ProductId && ws.WarehouseId == operationDto.WarehouseId);

            if (stock == null || stock.Quantity < operationDto.Quantity)
                throw new Exception("Insufficient stock.");

            stock.Quantity -= operationDto.Quantity;

            var movement = new StockMovement
            {
                ProductId = operationDto.ProductId,
                WarehouseId = operationDto.WarehouseId,
                Quantity = operationDto.Quantity,
                Type = MovementType.StockOut,
                Reason = operationDto.Reason,
                UserId = userId
            };

            await _movementRepository.AddAsync(movement);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task TransferAsync(StockOperationDto operationDto, string userId)
    {
        if (operationDto.ToWarehouseId == null) throw new Exception("Destination warehouse is required.");

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var sourceStock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(ws => ws.ProductId == operationDto.ProductId && ws.WarehouseId == operationDto.WarehouseId);

            if (sourceStock == null || sourceStock.Quantity < operationDto.Quantity)
                throw new Exception("Insufficient stock in source warehouse.");

            sourceStock.Quantity -= operationDto.Quantity;

            var destStock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(ws => ws.ProductId == operationDto.ProductId && ws.WarehouseId == operationDto.ToWarehouseId);

            if (destStock == null)
            {
                destStock = new WarehouseStock
                {
                    ProductId = operationDto.ProductId,
                    WarehouseId = operationDto.ToWarehouseId.Value,
                    Quantity = operationDto.Quantity
                };
                await _context.WarehouseStocks.AddAsync(destStock);
            }
            else
            {
                destStock.Quantity += operationDto.Quantity;
            }

            var movement = new StockMovement
            {
                ProductId = operationDto.ProductId,
                WarehouseId = operationDto.WarehouseId,
                ToWarehouseId = operationDto.ToWarehouseId,
                Quantity = operationDto.Quantity,
                Type = MovementType.Transfer,
                Reason = operationDto.Reason,
                UserId = userId
            };

            await _movementRepository.AddAsync(movement);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task AdjustAsync(StockOperationDto operationDto, string userId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var stock = await _context.WarehouseStocks
                .FirstOrDefaultAsync(ws => ws.ProductId == operationDto.ProductId && ws.WarehouseId == operationDto.WarehouseId);

            if (stock == null)
            {
                if (operationDto.Quantity < 0) throw new Exception("Cannot adjust to negative stock.");
                stock = new WarehouseStock
                {
                    ProductId = operationDto.ProductId,
                    WarehouseId = operationDto.WarehouseId,
                    Quantity = operationDto.Quantity
                };
                await _context.WarehouseStocks.AddAsync(stock);
            }
            else
            {
                if (stock.Quantity + operationDto.Quantity < 0)
                    throw new Exception("Adjustment would result in negative stock.");
                stock.Quantity += operationDto.Quantity;
            }

            var movement = new StockMovement
            {
                ProductId = operationDto.ProductId,
                WarehouseId = operationDto.WarehouseId,
                Quantity = Math.Abs(operationDto.Quantity),
                Type = MovementType.Adjustment,
                Reason = operationDto.Reason,
                UserId = userId
            };

            await _movementRepository.AddAsync(movement);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<IEnumerable<StockMovementDto>> GetMovementsByProductAsync(int productId)
    {
        var movements = await _movementRepository.GetByProductAsync(productId);
        return _mapper.Map<IEnumerable<StockMovementDto>>(movements);
    }

    public async Task<IEnumerable<StockMovementDto>> GetMovementsByWarehouseAsync(int warehouseId)
    {
        var movements = await _movementRepository.GetByWarehouseAsync(warehouseId);
        return _mapper.Map<IEnumerable<StockMovementDto>>(movements);
    }
}
