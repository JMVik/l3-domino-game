using Application.Messages.Commands.User;
using MediatR;

namespace Application.Common;

public interface ICommandHandler<in TCommand, TResponse> : IRequestHandler<TCommand, TResponse> where TCommand : IRequest<TResponse>
{
    Task<Unit> Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse> where TQuery : IRequest<TResponse>
{

}