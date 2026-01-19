using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class CreateRequestCommentCommand(RequestCommentCreateDto dto) : ICommand<RequestCommentGetDto>
{
    public RequestCommentCreateDto Dto { get; set; } = dto;
}
