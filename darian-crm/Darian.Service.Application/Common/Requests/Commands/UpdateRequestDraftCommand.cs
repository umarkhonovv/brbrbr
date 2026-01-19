using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class UpdateRequestDraftCommand(RequestDraftUpdateDto dto) : ICommand<RequestDraftGetDto>
{
    public RequestDraftUpdateDto Dto { get; set; } = dto;
}
