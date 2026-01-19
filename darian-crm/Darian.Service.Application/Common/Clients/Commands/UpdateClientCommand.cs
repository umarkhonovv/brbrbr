using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Clients.Commands;

public class UpdateClientCommand(ClientUpdateDto clientUpdateDto) : ICommand<ClientUpdateDto>
{
    public ClientUpdateDto ClientUpdateDto { get; set; } = clientUpdateDto;
}