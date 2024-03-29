using Application.Common;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts;

namespace Application.Messages.Queries;

public class TimerCheckQuery : IQuery<int>
{
    public required int LobbyId { get; set; }
}

public class TimerCheckQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<TimerCheckQuery, int>
{
    public Task<int> Handle(TimerCheckQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetTimerOfLobby(request.LobbyId));
    }
}