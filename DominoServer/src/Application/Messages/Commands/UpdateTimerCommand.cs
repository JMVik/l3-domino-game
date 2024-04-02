using Application.Common;
using Application.Exceptions;
using Application.Interfaces;

namespace Application.Messages.Commands.Lobby;

using DominoCommon.com.domino.common.Scripts;
using MediatR;

public class UpdateTimerCommand : ICommand<List<int>>
{
    public required int TimeElapsed { get; set; }
}

public class UpdateTimerCommandHandler(ILobbyManager lobbyManager) : ICommandHandler<UpdateTimerCommand, List<int>>
{
    public async Task<List<int>> Handle(UpdateTimerCommand request, CancellationToken cancellationToken)
    {
        await Task.CompletedTask;

        List<int> lobbyIdWithTimerExpired = new List<int>();
        List<Lobby> lobbies = lobbyManager.GetLobbiesWithTimerStarted();

        foreach (Lobby lobby in lobbies)
        {
            int newTimerDuration = lobby.Timer.Duration - request.TimeElapsed;
            if (newTimerDuration <= 0)
            {
                lobbyIdWithTimerExpired.Add(lobby.Id);
            }
            lobbyManager.UpdateTimerInLobby(lobby.Id, Math.Max(newTimerDuration, 0));
        }

        return lobbyIdWithTimerExpired;
    }
}