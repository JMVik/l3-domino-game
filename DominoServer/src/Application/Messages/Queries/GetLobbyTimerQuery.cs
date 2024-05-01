using Application.Common;
using Application.Interfaces.Managers;

using Timer = Domain.Timer;

namespace Application.Messages.Queries;

public class GetLobbyTimerQuery(int lobbyId) : IQuery<Timer>
{
    public int LobbyId { get; set; } = lobbyId;
}

public class TimerCheckQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<GetLobbyTimerQuery, Timer>
{
    public Task<Timer> Handle(GetLobbyTimerQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetTimerOfLobby(request.LobbyId));
    }
}