using Darian.Service.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Darian.Service.Application.DTOs.Tasks;

public class TaskGetDto
{
    public int Id { get; set; }

    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    public string? NotifyAt { get; set; }
    public string DeadlineAt { get; set; } = default!;
    public string? PostAt { get; set; }
    public string? CompletedAt { get; set; }
    public string? ClosedAt { get; set; }

    public bool IsCompleted { get; set; }
    public string? CompletedComment { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ETaskType Type { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public EDocStatus Status { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public EPriorty Priorty { get; set; }

    public int? RequestId { get; set; }
    public int? RequestDraftId { get; set; }

    public int AssignedToId { get; set; }
    public string AssignedToFirstName { get; set; } = default!;
    public string? AssignedToLastName { get; set; }
    public string AssignedToUserName { get; set; } = default!;
    public string AssignedToPhoneNumber { get; set; } = default!;
    public string AssignedToRole { get; set; } = default!;

    public int CreatedById { get; set; }
    public string CreatedByFirstName { get; set; } = default!;
    public string? CreatedByLastName { get; set; }
    public string CreatedByUserName { get; set; } = default!;
    public string CreatedByPhoneNumber { get; set; } = default!;
    public string CreatedByRole { get; set; } = default!;

    public bool IsOverDue { get; set; }
    public bool IsCanceled { get; set; }

    public ICollection<TaskCommentGetDto> Comments { get; set; } = [];
}
