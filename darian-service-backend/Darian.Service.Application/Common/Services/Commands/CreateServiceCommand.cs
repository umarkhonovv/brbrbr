using Darian.Service.Application.DTOs.Services;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Services;

namespace Darian.Service.Application.Common.Services.Commands;

public class CreateServiceCommand(ServiceCreateDto createDto) : ICommand<ServiceEntity>
{
    public ServiceCreateDto CreateDto { get; set; } = createDto;
}