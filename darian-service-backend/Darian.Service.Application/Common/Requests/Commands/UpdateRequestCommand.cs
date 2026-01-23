using Darian.Service.Application.Common.Requests.Services;
using Darian.Service.Application.Common.Workers.Service;
using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class UpdateRequestCommand(RequestUpdateDto requestUpdateDto) : ICommand<(bool, RequestWarningGetDto? warning)>
{
    public RequestUpdateDto RequestUpdateDto { get; set; } = requestUpdateDto;
}