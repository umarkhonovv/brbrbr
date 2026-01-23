using MediatR;

namespace Darian.Service.Domain.Common.Commands;

/// <summary>
/// Represents a command in a CQRS (Command Query Responsibility Segregation) architecture.
/// </summary>
public interface ICommand<out TResult> : IRequest<TResult>
{
}

/// <summary>
/// Marker interface for commands.
/// </summary>
public interface ICommand : IRequest
{
}