using Darian.Service.Application.DTOs.Requests;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Requests.Commands;

public class UpdateRequestStatusCommand(UpdateRequestStatusDto  updateRequestStatusDto) : ICommand<bool>
{
    public UpdateRequestStatusDto UpdateRequestStatusDto { get; set; } = updateRequestStatusDto;
}