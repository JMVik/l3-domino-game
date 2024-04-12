using Application.Common;
using Application.Exceptions;
using Application.Exceptions.Connection;
using Application.Interfaces;

using MediatR;

namespace Application.Messages.Commands;

public class JoinGlobalChatCommand : ICommand
{
    public required IClient Client { get; set; }
}

public class JoinGlobalChatCommandHandler(IChatManager chatManager) : ICommandHandler<JoinGlobalChatCommand, Unit>
{
    public Task<Unit> Handle(JoinGlobalChatCommand request, CancellationToken cancellationToken)
    {
        if (!request.Client.IsLoggedIn)
        {
            throw new ClientNotLoggedInException("Client is not logged in");
        }

        if (chatManager.ClientIsInChat(request.Client, chatManager.GlobalChatId))
        {
            throw new ClientAlreadyInChatException("Client is already in global chat");
        }

        chatManager.ClientJoinChat(request.Client, chatManager.GlobalChatId);

        return Task.FromResult(Unit.Value);
    }
}