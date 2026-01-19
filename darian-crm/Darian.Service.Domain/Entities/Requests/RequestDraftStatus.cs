using Darian.Service.Domain.Common.Entities;

namespace Darian.Service.Domain.Entities.Requests;

public class RequestDraftStatus : Entity
{
    public string Name { get; set; } = default!;

    public ICollection<ClientRequestDraft> Drafts { get; set; } = [];
}
