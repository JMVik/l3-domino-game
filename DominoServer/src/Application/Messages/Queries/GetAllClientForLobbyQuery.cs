using Application.Common;
using Application.Interfaces;

namespace Application.Messages.Queries;

public class GetAllClientForLobbyQuery : IQuery<List<IClient>>
{
    public required int LobbyId { get; set; }
}

public class GetAllClientForLobbyQueryHandler(ILobbyManager lobbyManager) : IQueryHandler<GetAllClientForLobbyQuery, List<IClient>>
{
    public Task<List<IClient>> Handle(GetAllClientForLobbyQuery request, CancellationToken cancellationToken)
    {
        return Task.FromResult(lobbyManager.GetAllClientForLobby(request.LobbyId));
    }
}