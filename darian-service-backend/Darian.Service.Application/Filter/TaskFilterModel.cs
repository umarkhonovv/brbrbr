using Darian.Service.Domain.Enums;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Darian.Service.Application.Filter;

public class TaskFilterModel : FilterPagination
{
    public int? Id { get; set; }

    public string? Title { get; set; }

    public bool? IsCompleted { get; set; }

    [JsonConverter(typeof(StringEnumConverter))]
    public ETaskType? Type { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public EDocStatus? Status { get; set; }
    [JsonConverter(typeof(StringEnumConverter))]
    public EPriorty? Priorty { get; set; }

    public DateOnly? MinDeadline { get; set; }
    public DateOnly? MaxDeadline { get; set; }

    public int? AssignedToId { get; set; }
    public string? AssignedTo { get; set; }

    public int? CreatedById { get; set; }
    public string? CreatedBy { get; set; }

    public int? RequestId { get; set; }
    public int? RequestDraftId { get; set; }

    // Comments
    public int? CommetId { get; set; }

    public string? Comment { get; set; }

    public int? CommentUserId { get; set; }
    public string? CommentUser { get; set; }

    public bool? IsOverDue { get; set; }
    public bool? IsCancelled { get; set; }
}
