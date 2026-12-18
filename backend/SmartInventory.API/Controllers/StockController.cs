using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartInventory.Application.DTOs.Stock;
using SmartInventory.Application.Interfaces;

namespace SmartInventory.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StockController : ControllerBase
{
    private readonly IStockService _stockService;

    public StockController(IStockService stockService)
    {
        _stockService = stockService;
    }

    [HttpPost("in")]
    public async Task<IActionResult> StockIn(StockOperationDto operationDto)
    {
        await _stockService.StockInAsync(operationDto, GetUserId());
        return Ok(new { message = "Stock-in successful" });
    }

    [HttpPost("out")]
    public async Task<IActionResult> StockOut(StockOperationDto operationDto)
    {
        await _stockService.StockOutAsync(operationDto, GetUserId());
        return Ok(new { message = "Stock-out successful" });
    }

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(StockOperationDto operationDto)
    {
        await _stockService.TransferAsync(operationDto, GetUserId());
        return Ok(new { message = "Stock transfer successful" });
    }

    [HttpPost("adjust")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<IActionResult> Adjust(StockOperationDto operationDto)
    {
        await _stockService.AdjustAsync(operationDto, GetUserId());
        return Ok(new { message = "Stock adjustment successful" });
    }

    [HttpGet("movements/product/{productId}")]
    public async Task<IActionResult> GetProductMovements(int productId)
    {
        var movements = await _stockService.GetMovementsByProductAsync(productId);
        return Ok(movements);
    }

    [HttpGet("movements/warehouse/{warehouseId}")]
    public async Task<IActionResult> GetWarehouseMovements(int warehouseId)
    {
        var movements = await _stockService.GetMovementsByWarehouseAsync(warehouseId);
        return Ok(movements);
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
    }
}
