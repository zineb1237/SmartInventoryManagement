using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartInventory.Application.DTOs.PurchaseOrder;
using SmartInventory.Application.Interfaces;

namespace SmartInventory.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly IPurchaseOrderService _poService;

    public PurchaseOrdersController(IPurchaseOrderService poService)
    {
        _poService = poService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pos = await _poService.GetAllAsync();
        return Ok(pos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var po = await _poService.GetByIdAsync(id);
        if (po == null) return NotFound();
        return Ok(po);
    }

    [HttpPost]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<IActionResult> Create(CreatePurchaseOrderDto createDto)
    {
        var po = await _poService.CreateAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = po.Id }, po);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Policy = "ManagerOnly")]
    public async Task<IActionResult> UpdateStatus(int id, UpdatePurchaseOrderStatusDto statusDto)
    {
        if (id != statusDto.Id) return BadRequest();
        await _poService.UpdateStatusAsync(statusDto, GetUserId());
        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(int id)
    {
        await _poService.DeleteAsync(id);
        return NoContent();
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "Unknown";
    }
}
