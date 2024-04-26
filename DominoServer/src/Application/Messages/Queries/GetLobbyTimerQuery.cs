using Application.Common;
using Application.Interfaces.Managers;
using Timer = DominoCommon.com.domino.common.Scripts.Domain.Timer;

namespace Application.Messages.Queries;

public class GetLobbyTimerQuery : IQuery<Timer>
{
    public required int LobbyId { get; set; }
}

public class TimerCheckQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<GetLobbyTimerQuery, Timer>
{
    public Task<Timer> Handle(GetLobbyTimerQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetTimerOfLobby(request.LobbyId));
    }
}