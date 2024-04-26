using Application.Common;
using Application.Interfaces.Managers;
using DominoCommon.com.domino.common.Scripts.Domain;

namespace Application.Messages.Queries;

public class GetAllLobbiesQuery : IQuery<List<Lobby>>
{
}

public class GetAllLobbiesQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<GetAllLobbiesQuery, List<Lobby>>
{
    public Task<List<Lobby>> Handle(GetAllLobbiesQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetAllLobbies());
    }
}