using Darian.Service.Domain.Common.Entities;
using System.Text.Json.Serialization;

namespace Darian.Service.Domain.Entities.Installments;

public class InstallmentAsset : Entity
{
    public string Key { get; set; } = null!;

    // Foreign key
    public int? InstallmentId { get; set; }

    [JsonIgnore]
    // Navigation
    public Installment? Installment { get; set; }
}