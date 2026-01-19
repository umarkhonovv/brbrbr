namespace Darian.Service.Application.DTOs.Installments;

public class InstallmentUpdateDto
{
    public int Id { get; set; }

    public string? SerialNumber { get; set; }
    public string? Comment { get; set; }

    public DateOnly SalesDate { get; set; }
    public DateOnly InstallationDate { get; set; }
    public DateOnly WarrantyDate { get; set; }

    public ICollection<InstallmentAssetUpdateDto> Assets { get; set; } = [];
}