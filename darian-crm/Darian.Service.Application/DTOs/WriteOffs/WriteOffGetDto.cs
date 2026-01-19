namespace Darian.Service.Application.DTOs.WriteOffs;

public class WriteOffGetDto
{
    public int Id { get; set; }

    public string? Code { get; set; }

    public int ItemId { get; set; }

    public string ItemCode { get; set; } = null!;

    public string ItemGroupName { get; set; } = null!;

    public string ItemBrand { get; set; } = null!;

    public string? Model { get; set; }

    public decimal Quantity { get; set; }

    public string? SerialNumber { get; set; }

    public decimal UnitPrice { get; set; }

    public int? WarehouseId { get; set; }

    public string? WarehouseName { get; set; }

    public int? BinLocationId { get; set; }

    public string? BinLocationName { get; set; }

    public int? BinLocationCellId { get; set; }

    public string? BinLocationCellName { get; set; }

    public int WriteOffReasonId { get; set; }

    public string WriteOffReasonName { get; set; } = null!;

    public int WriteOffStatusId { get; set; }

    public string WriteOffStatusName { get; set; } = null!;

    public string? Description { get; set; }

    public DateOnly DocDate { get; set; }

    public DateOnly? SalesDate { get; set; }

    public int? WorkerId { get; set; }

    public string? WorkerName { get; set; }

    public string? AssetKey { get; set; }

    public int? ClientId { get; set; }

    public string? ClientName { get; set; }

    public string? ClientAddress { get; set; }

    public string? ClientPhone { get; set; }

    public int? CreatedById { get; set; }
    public string CreatedByFirstName { get; set; } = null!;
    public string? CreatedByLastName { get; set; }
    public string? CreatedByEmail { get; set; }
    public string? CreatedByPhoneNumber { get; set; }
    public string CreatedByUserName { get; set; } = default!;
}