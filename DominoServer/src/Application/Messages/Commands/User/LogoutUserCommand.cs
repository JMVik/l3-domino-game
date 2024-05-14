using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.User;

using Domain;

public class LogoutUserCommand(IClient client) : ICommand
{
    public IClient Client { get; set; } = client;
}

public class LogoutUserCommandHandler(ITokenManager tokenManager, ILobbyManager lobbyManager, IChatManager chatManager) : ICommandHandler<LogoutUserCommand, Unit>
{
    public Task<Unit> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        Lobby? lobbyClient = lobbyManager.GetLobbyForClient(request.Client);
        if (lobbyClient is not null)
        {
            lobbyManager.RemovePlayerFromLobby(request.Client, lobbyClient.Id);
        }

        List<Chat> chatsClient = chatManager.GetChatsForClient(request.Client);
        foreach (Chat chat in chatsClient)
        {
            chatManager.ClientLeaveChat(request.Client, chat.Id);
        }

        tokenManager.RemoveTokenForClientIfPresent(request.Client);
        request.Client.IsLoggedIn = false;
        request.Client.User = null;
        return Task.FromResult(Unit.Value);
    }
}