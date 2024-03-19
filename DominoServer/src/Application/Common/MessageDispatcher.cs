using MediatR;

namespace Application.Common;

public class MessageDispatcher : IMessageDispatcher
{
    private readonly IMediator mediator;

    public MessageDispatcher(IMediator mediator)
    {
        this.mediator = mediator;
    }

    public Task<TResponse> Dispatch<TResponse>(ICommand<TResponse> command)
    {
        return mediator.Send(command);
    }

    public Task<TResponse> Dispatch<TResponse>(IQuery<TResponse> query)
    {
        return mediator.Send(query);
    }
}
