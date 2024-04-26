using Application.Common;
using Application.Exceptions.Player;
using Application.Interfaces;

namespace Application.Messages.Commands.Lobby;

using Application.Interfaces.Managers;
using DominoCommon.com.domino.common.Scripts.Domain;

public class ReadyStateChangeCommand : ICommand<int>
{
    public required IClient ReadyStateChangePlayer { get; set; }
}

public class ReadyStateChangeCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<ReadyStateChangeCommand, int>
{
    public async Task<int> Handle(ReadyStateChangeCommand request, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;

        Lobby lobby = lobbyManager.GetLobbyForClient(request.ReadyStateChangePlayer) ?? throw new PlayerNotInTheLobbyException("Player is not in this lobby");

        lobbyManager.ReadyPlayerStateChange(request.ReadyStateChangePlayer, lobby.Id);
        
        return lobby.Id;
    }
}