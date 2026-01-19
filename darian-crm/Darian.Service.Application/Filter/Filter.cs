using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Application.Filter;

public class Filter
{
    public string OrderBy { get; set; } = nameof(IAuditableEntity.Id);
    public string OrderType { get; set; } = "desc";
}
