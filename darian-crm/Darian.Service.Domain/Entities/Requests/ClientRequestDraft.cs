using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Tasks;

namespace Darian.Service.Domain.Entities.Requests;

public class ClientRequestDraft : AuditableEntity
{
    public int ClientId { get; set; }
    public Client Client { get; set; } = default!;

    public int? ItemGroupId { get; set; }
    public ItemGroup? ItemGroup { get; set; }

    public int? ItemBrandId { get; set; }
    public ItemBrand? ItemBrand { get; set; }

    public string? ItemModel { get; set; }

    public string? AccountPhone { get; set; }

    public DateTimeOffset? CloseTime { get; set; }

    public int RequestDraftStatusId { get; set; }
    public RequestDraftStatus RequestDraftStatus { get; set; } = default!;

    public ICollection<ClientRequestDraftComment> Comments { get; set; } = [];
    public ICollection<TaskEntity> Tasks { get; set; } = [];
}
