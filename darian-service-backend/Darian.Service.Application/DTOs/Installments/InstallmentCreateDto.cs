namespace Darian.Service.Application.DTOs.Installments;

public class InstallmentCreateDto
{
    public int ItemId { get; set; }
    public int ClientId { get; set; }
    public int UserId { get; set; }

    public string? SerialNumber { get; set; }
    public string? Comment { get; set; }

    public DateOnly SalesDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly WarrantyDate { get; set; }

    public ICollection<InstallmentAssetCreateDto> Assets { get; set; } = [];
}