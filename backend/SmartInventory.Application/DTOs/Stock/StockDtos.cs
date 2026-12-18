using SmartInventory.Domain.Entities;

namespace SmartInventory.Application.DTOs.Stock;

public class StockOperationDto
{
    public int ProductId { get; set; }
    public int WarehouseId { get; set; }
    public int? ToWarehouseId { get; set; }
    public int Quantity { get; set; }
    public string? Reason { get; set; }
}

public class StockMovementDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int? ToWarehouseId { get; set; }
    public string? ToWarehouseName { get; set; }
    public int Quantity { get; set; }
    public MovementType Type { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
    public string UserId { get; set; } = string.Empty;
}
