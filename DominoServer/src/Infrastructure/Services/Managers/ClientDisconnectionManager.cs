using Application;
using Application.Common;
using Application.Interfaces;
using Application.Messages.Queries.Lobby;

using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

namespace Infrastructure.Services.Managers;

public class ClientDisconnectionManager(IMessageDispatcher dispatcher)
{
    public async Task ProcessDisconnection(DisconnectionResult disconnectionResult)
    {
        if (disconnectionResult.LobbyId is not null)
        {
            await SendPlayerLeftToAllClientsInLobby(disconnectionResult);
        }
    }

    private async Task SendPlayerLeftToAllClientsInLobby(DisconnectionResult disconnectionResult)
    {
        List<IClient> clientsInLobby = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(disconnectionResult.LobbyId!.Value));
        NetworkFrame frameToBeSended = new(MessageFrameBuilder.PlayerLeftLobbyFrame(DtoBuilder.GetPlayerDto(disconnectionResult.UserConcerned!)));
        foreach (IClient client in clientsInLobby)
        {
            await client.SendAsync(frameToBeSended);
        }
    }
}
