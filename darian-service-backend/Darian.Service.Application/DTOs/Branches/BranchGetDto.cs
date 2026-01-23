using Darian.Service.Application.DTOs.Auditables;

namespace Darian.Service.Application.DTOs.Branches;

public class BranchGetDto
{
    public int Count { get; set; }

    public List<BranchLines> Branches { get; set; } = [];
}

public class BranchLines //: AuditableDto
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int RegionId { get; set; }

    public string RegionName { get; set; } = null!;

    public string Manager { get; set; } = null!;
}