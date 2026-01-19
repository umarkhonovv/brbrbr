namespace Darian.Service.Application.Filter;

public class UsersFilterModel : FilterPagination
{
    public string? Name { get; set; }

    public string? Contacts { get; set; }

    public bool? IsCanceled { get; set; }

    public int RoleId { get; set; }

    public int BranchId { get; set; }

    public int StatusId { get; set; }

    public DateTime? LastLogin { get; set; }
}