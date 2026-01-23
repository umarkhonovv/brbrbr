using Darian.Service.Application.EventBus.Brokers;
using Darian.Service.Application.Serializers;
using Darian.Service.Domain.Common.Events;
using MediatR;

namespace Darian.Service.Infrastructure.EventBus.Brokers;

public class EventBusBroker(
    IJsonSerializationSettingsProvider jsonSerializationSettingsProvider,
    IPublisher mediator
    ) : IEventBusBroker
{
    public ValueTask PublishLocalAsync<TEvent>(TEvent command, CancellationToken cancellationToken) where TEvent : IEvent
    {
        return new ValueTask(mediator.Publish(command, cancellationToken));
    }
}