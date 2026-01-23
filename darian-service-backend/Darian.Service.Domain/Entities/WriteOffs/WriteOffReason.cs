using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Writeoffs;

public class WriteOffReason : Entity
{
    public string Name { get; set; } = null!;
    
    public List<WriteOff> WriteOffs { get; set; } = [];
    
}