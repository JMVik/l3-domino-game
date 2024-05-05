using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Game;
using Application.Messages.Commands.Lobby;
using Application.Messages.Queries;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

namespace Infrastructure.Services.ServerUpdate;

public class LobbyServerUpdater(IMessageDispatcher dispatcher)
{
    private TimeSpan timeElapsedForLobby;

    public async Task UpdateAsync(TimeSpan deltaTime)
    {
        timeElapsedForLobby += deltaTime;

        await CheckForTimerInLobbies();
    }

    private async Task CheckForTimerInLobbies()
    {
        if (timeElapsedForLobby.TotalSeconds < 1)
        {
            return;
        }

        List<int> lobbiesWithTimerExpired = await dispatcher.Dispatch(new UpdateLobbyTimerCommand((int)timeElapsedForLobby.TotalSeconds));

        timeElapsedForLobby -= new TimeSpan(0, 0, (int)timeElapsedForLobby.TotalSeconds);

        foreach (int lobbyId in lobbiesWithTimerExpired)
        {
            List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery(lobbyId));
            await SendTimerExpiredToAllClientInLobby(clients);
            await dispatcher.Dispatch(new CreateGameCommand(lobbyId));
            await dispatcher.Dispatch(new DeleteLobbyCommand(lobbyId));
        }
    }

    private static async Task SendTimerExpiredToAllClientInLobby(List<IClient> clients)
    {
        foreach (IClient clientInLobby in clients)
        {
            await clientInLobby.SendAsync(new NetworkFrame(MessageFrameBuilder.LobbyTimerUpdatedFrame(new TimerDto
            {
                Duration = 0,
                HasStarted = true
            })));
        }
    }
}
