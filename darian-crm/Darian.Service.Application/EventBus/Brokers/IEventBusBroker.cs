using Darian.Service.Domain.Common.Events;

namespace Darian.Service.Application.EventBus.Brokers;

/// <summary>
/// Represents a generic interface for an event bus broker, which facilitates the publishing and subscribing to events.
/// </summary>
public interface IEventBusBroker
{
    ValueTask PublishLocalAsync<TEvent>(TEvent command, CancellationToken cancellationToken) where TEvent : IEvent;
}
