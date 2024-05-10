using Application.Common;
using Application.Exceptions.Chat;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.Chat;

public class LeaveGlobalChatCommand(IClient client) : ICommand
{
    public IClient Client { get; set; } = client;
}

public class LeaveGlobalChatCommandHandler(IChatManager chatManager) : ICommandHandler<LeaveGlobalChatCommand, Unit>
{
    public Task<Unit> Handle(LeaveGlobalChatCommand request, CancellationToken cancellationToken)
    {
        if (!chatManager.ClientIsInChat(request.Client, chatManager.GlobalChatId))
        {
            throw new ClientNotInChatException("Client isn't in the global chat");
        }

        chatManager.ClientLeaveChat(request.Client, chatManager.GlobalChatId);
        return Task.FromResult(Unit.Value);
    }
}