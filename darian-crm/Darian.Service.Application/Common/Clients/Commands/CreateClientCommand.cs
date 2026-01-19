using Darian.Service.Application.DTOs.Clients;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Clients.Commands;

public class CreateClientCommand(ClientCreateDto clientCreateDto) : ICommand<ClientCreateDto>
{
    public ClientCreateDto ClientCreateDto { get; set; } = clientCreateDto;
}