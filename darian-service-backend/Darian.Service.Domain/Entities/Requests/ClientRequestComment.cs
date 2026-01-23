using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Users;

namespace Darian.Service.Domain.Entities.Requests;

public class ClientRequestComment : Entity
{
    public string Comment { get; set; } = default!;

    public DateTimeOffset PostTime { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public int ClientRequestId { get; set; }
    public ClientRequest ClientRequest { get; set; } = default!;
}
