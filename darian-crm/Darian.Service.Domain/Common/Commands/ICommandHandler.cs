using MediatR;

namespace Darian.Service.Domain.Common.Commands;

/// <summary>
///     Represents a handler for processing commands in a CQRS (Command Query Responsibility Segregation) architecture.
/// </summary>
public interface ICommandHandler<in TCommand, TResult> : IRequestHandler<TCommand, TResult> where TCommand : ICommand<TResult>
{
}

/// <summary>
///     Represents a handler for processing commands in a CQRS (Command Query Responsibility Segregation) architecture.
/// </summary>
public interface ICommandHandler<in TCommand> : IRequestHandler<TCommand> where TCommand : ICommand
{
}