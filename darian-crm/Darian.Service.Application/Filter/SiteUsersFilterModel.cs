using System.ComponentModel.DataAnnotations;

namespace Darian.Service.Application.Filter;

public class SiteUsersFilterModel
{
    [Required] public int CompanyId { get; set; }
    
    public string? Name { get; set; }
}