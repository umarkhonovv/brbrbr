using Darian.Service.Domain.Common.Events;
using Darian.Service.Domain.Entities.Usages;

namespace Darian.Service.Application.Common.Usages.Events;

public class UsageCreatedEvent(List<UsageItem> usageItems) : Event
{
    public List<UsageItem> UsageItems { get; set; } = usageItems;
}