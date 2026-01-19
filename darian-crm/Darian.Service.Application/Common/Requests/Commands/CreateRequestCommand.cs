using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Requests;

namespace Darian.Service.Application.Common.Requests.Commands;

public class CreateRequestCommand(RequestCreateDto requestCreateDto) : ICommand<(ClientRequest request, RequestWarningGetDto? warning)>
{
    public RequestCreateDto RequestCreateDto { get; set; } = requestCreateDto;
}