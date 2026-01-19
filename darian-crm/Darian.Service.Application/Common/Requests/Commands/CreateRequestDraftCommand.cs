using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class CreateRequestDraftCommand(RequestDraftCreateDto dto) : ICommand<RequestDraftGetDto>
{
    public RequestDraftCreateDto Dto { get; set; } = dto;
}
