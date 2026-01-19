using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Entities.Tasks;

public class TaskComment : Entity
{
    public string Comment { get; set; } = default!;

    public DateTimeOffset PostTime { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public int TaskId { get; set; }
    public TaskEntity Task { get; set; } = default!;
}
