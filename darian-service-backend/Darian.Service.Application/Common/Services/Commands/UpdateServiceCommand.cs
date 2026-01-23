using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Common.Commands;

namespace Darian.Service.Application.Common.Services.Commands;

public class UpdateServiceCommand(ServiceUpdateDto serviceUpdateDto) : ICommand<ServiceUpdateDto>
{
    public ServiceUpdateDto ServiceUpdateDto { get; set; } = serviceUpdateDto;
}