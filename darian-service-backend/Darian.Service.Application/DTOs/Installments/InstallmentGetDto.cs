namespace Darian.Service.Application.DTOs.Installments;

public class InstallmentGetDto
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public string ClientCardCode { get; set; } = null!;
    public string ClientCardName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string ClientAddress { get; set; } = null!;
    public int RegionId { get; set; }
    public string? Region { get; set; }
    public int DistrictId { get; set; }
    public string? District { get; set; }
    public int? VillageId { get; set; }
    public string? Village { get; set; }

    public int ItemId { get; set; }
    public string ItemCode { get; set; } = default!;
    public int? ItemGroupId { get; set; }
    public string? ItemGroup { get; set; }
    public int? ItemBrandId { get; set; }
    public string? ItemBrand { get; set; }
    public int? ItemModelId { get; set; }
    public string? ItemModel { get; set; }

    public int UserId { get; set; }
    public string FirstName { get; set; } = null!;
    public string? LastName { get; set; }
    public int RoleId { get; set; }
    public string RoleName { get; set; } = null!;

    public string? SerialNumber { get; set; }
    public string? Comment { get; set; }

    public DateOnly SalesDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly WarrantyDate { get; set; }

    public IEnumerable<InstallmentAssetGetDto> Assets = [];
}