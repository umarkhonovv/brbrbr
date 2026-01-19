using Darian.Service.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Darian.Service.Application.DTOs.Tasks;

public class TaskUpdateDto
{
    public int Id { get; set; }

    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    public DateTimeOffset? NotifyAt { get; set; }
    public DateTimeOffset DeadlineAt { get; set; }

    public bool IsCompleted { get; set; }
    public string? CompletedComment { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public EPriorty Priorty { get; set; }

    public int AssignedToId { get; set; }
}
