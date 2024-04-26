using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;

namespace Application.Messages.Queries;

public class GetAllClientsForLobbyQuery : IQuery<List<IClient>>
{
    public required int LobbyId { get; set; }
}

public class GetAllClientForLobbyQueryHandler(ILobbyManager lobbyManager, IClientManager clientManager) : IQueryHandler<GetAllClientsForLobbyQuery, List<IClient>>
{
    public Task<List<IClient>> Handle(GetAllClientsForLobbyQuery request, CancellationToken cancellationToken)
    {
        List<IClient> clientsInLobby = [];
        List<IClient> clients = clientManager.GetAllClients();
        foreach (IClient client in clients)
        {
            if (lobbyManager.PlayerIsInLobby(client, request.LobbyId))
            {
                clientsInLobby.Add(client);
            }
        }
        return Task.FromResult(clientsInLobby);
    }
}