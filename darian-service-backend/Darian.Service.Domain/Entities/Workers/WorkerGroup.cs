using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Workers;

public class WorkerGroup : Entity
{
    public string Name { get; set; } = null!;

    public ICollection<Worker> Workers { get; set; } = new List<Worker>();
}