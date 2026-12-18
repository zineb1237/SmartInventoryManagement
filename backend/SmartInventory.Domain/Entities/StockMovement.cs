using SmartInventory.Domain.Common;

namespace SmartInventory.Domain.Entities;

public enum MovementType
{
    StockIn,
    StockOut,
    Transfer,
    Adjustment
}

public class StockMovement : BaseEntity
{
    public int ProductId { get; set; }
    public virtual Product Product { get; set; } = null!;

    public int WarehouseId { get; set; }
    public virtual Warehouse Warehouse { get; set; } = null!;

    public int? ToWarehouseId { get; set; }
    public virtual Warehouse? ToWarehouse { get; set; }

    public int Quantity { get; set; }
    public MovementType Type { get; set; }
    public string? Reason { get; set; }
    public string UserId { get; set; } = string.Empty;
}
