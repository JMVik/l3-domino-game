using Application.Common;
using Application.Exceptions.Chat;
using Application.Interfaces;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.Chat;

public class JoinGlobalChatCommand(IClient client) : ICommand<int>
{
    public IClient Client { get; set; } = client;
}

public class JoinGlobalChatCommandHandler(IChatManager chatManager) : ICommandHandler<JoinGlobalChatCommand, int>
{
    public Task<int> Handle(JoinGlobalChatCommand request, CancellationToken cancellationToken)
    {
        if (chatManager.ClientIsInChat(request.Client, chatManager.GlobalChatId))
        {
            throw new ClientAlreadyInChatException("Client is already in global chat");
        }

        chatManager.ClientJoinChat(request.Client, chatManager.GlobalChatId);

        return Task.FromResult(chatManager.GlobalChatId);
    }
}