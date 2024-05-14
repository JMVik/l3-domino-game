using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;

namespace Application.Messages.Commands.User;

using Domain;

public class LogoutUserCommand(IClient client) : ICommand<DisconnectionResult>
{
    public IClient Client { get; set; } = client;
}

public class LogoutUserCommandHandler(ITokenManager tokenManager, ILobbyManager lobbyManager, IChatManager chatManager) : ICommandHandler<LogoutUserCommand, DisconnectionResult>
{
    public Task<DisconnectionResult> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        DisconnectionResult result = new(request.Client.User);

        if (!request.Client.IsLoggedIn)
        {
            return Task.FromResult(result);
        }

        Lobby? lobbyClient = lobbyManager.GetLobbyForClient(request.Client);
        if (lobbyClient is not null)
        {
            lobbyManager.RemovePlayerFromLobby(request.Client, lobbyClient.Id);
            if (lobbyManager.ExistById(lobbyClient.Id))
            {
                result.LobbyId = lobbyClient.Id;
            }
        }

        List<Chat> chatsClient = chatManager.GetChatsForClient(request.Client);
        foreach (Chat chat in chatsClient)
        {
            chatManager.ClientLeaveChat(request.Client, chat.Id);
        }

        tokenManager.RemoveTokenForClientIfPresent(request.Client);
        request.Client.IsLoggedIn = false;
        //request.Client.User = null; // Is it worth it to set it to null ?
        return Task.FromResult(result);
    }
}