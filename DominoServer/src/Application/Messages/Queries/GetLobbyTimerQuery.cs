using Application.Common;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts;

namespace Application.Messages.Queries;

public class GetLobbyTimerQuery : IQuery<int>
{
    public required int LobbyId { get; set; }
}

public class TimerCheckQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<GetLobbyTimerQuery, int>
{
    public Task<int> Handle(GetLobbyTimerQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetTimerOfLobby(request.LobbyId));
    }
}