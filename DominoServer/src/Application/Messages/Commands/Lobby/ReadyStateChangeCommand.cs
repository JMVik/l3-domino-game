using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;

namespace Application.Messages.Commands.Lobby;

using Application.Interfaces.Managers;

using Domain;

public class ReadyStateChangeCommand : ICommand<int>
{
    public required IClient ReadyStateChangePlayer { get; set; }
}

public class ReadyStateChangeCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<ReadyStateChangeCommand, int>
{
    public Task<int> Handle(ReadyStateChangeCommand request, CancellationToken cancellationToken)
    {
        Lobby lobby = lobbyManager.GetLobbyForClient(request.ReadyStateChangePlayer) ?? throw new PlayerNotInTheLobbyException("Player is not in this lobby");

        lobbyManager.ReadyPlayerStateChange(request.ReadyStateChangePlayer, lobby.Id);
        
        return Task.FromResult(lobby.Id);
    }
}