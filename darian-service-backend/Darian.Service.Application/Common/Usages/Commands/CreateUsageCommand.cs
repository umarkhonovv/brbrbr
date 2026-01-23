using Darian.Service.Application.DTOs.Usages;
using Darian.Service.Domain.Common.Commands;
using Darian.Service.Domain.Entities.Usages;

namespace Darian.Service.Application.Common.Usages.Commands;

public class CreateUsageCommand(UsageCreateDto usageCreateDto) : ICommand<Usage>
{
    public UsageCreateDto UsageCreateDto { get; set; } = usageCreateDto;
}