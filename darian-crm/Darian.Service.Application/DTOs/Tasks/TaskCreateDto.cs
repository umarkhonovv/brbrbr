using Darian.Service.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Darian.Service.Application.DTOs.Tasks;

public class TaskCreateDto
{
    public string Title { get; set; } = default!;
    public string? Description { get; set; }

    public DateTimeOffset? NotifyAt { get; set; }
    public DateTimeOffset DeadlineAt { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ETaskType Type { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public EPriorty Priorty { get; set; }

    public int? RequestId { get; set; }
    public int? RequestDraftId { get; set; }

    public int AssignedToId { get; set; }
}
