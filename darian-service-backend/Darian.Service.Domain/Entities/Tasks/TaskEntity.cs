using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Enums;

namespace Darian.Service.Domain.Entities.Tasks;

public class TaskEntity : AuditableEntity
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    public DateTimeOffset DeadlineAt { get; set; }
    public DateTimeOffset? NotifyAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset? ClosedAt { get; set; }

    public bool IsNotified { get; set; }
    public bool IsNotifiedForDeadline { get; set; }

    public bool IsCompleted { get; set; }
    public string? CompletedComment { get; set; }

    public ETaskType Type { get; set; }
    public EDocStatus Status { get; set; }
    public EPriorty Priorty { get; set; }

    public int AssignedToId { get; set; }
    public User AssignedTo { get; set; } = default!;

    public int? RequestId { get; set; }
    public ClientRequest? Request { get; set; }

    public int? RequestDraftId { get; set; }
    public ClientRequestDraft? RequestDraft { get; set; }

    public ICollection<TaskComment> Comments { get; set; } = [];
}
