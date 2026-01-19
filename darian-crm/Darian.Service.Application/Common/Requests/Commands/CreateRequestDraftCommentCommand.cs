using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class CreateRequestDraftCommentCommand(RequestDraftCommentCreateDto dto) : ICommand<RequestDraftCommentGetDto>
{
    public RequestDraftCommentCreateDto Dto { get; set; } = dto;
}
