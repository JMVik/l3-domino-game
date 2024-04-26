using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands;
using Application.Messages.Commands.Game;
using Application.Messages.Queries;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

namespace Infrastructure.Services;

public class ServerUpdater(IMessageDispatcher dispatcher)
{
    private TimeSpan timeElapsed;

    public async Task UpdateAsync(TimeSpan deltaTime)
    {
        timeElapsed += deltaTime;

        if (timeElapsed.TotalSeconds < 1)
        {
            return;
        }

        List<int> lobbiesWithTimerExpired = await dispatcher.Dispatch(new UpdateTimerCommand
        {
            TimeElapsed = (int)timeElapsed.TotalSeconds
        });

        timeElapsed = TimeSpan.Zero;

        foreach (int lobbyId in lobbiesWithTimerExpired)
        {
            List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery
            {
                LobbyId = lobbyId
            });
            
            await SendTimerExpiredToAllClientInLobby(clients);

            await dispatcher.Dispatch(new CreateGameCommand
            {
                LobbyId = lobbyId
            });
        }
    }

    private static async Task SendTimerExpiredToAllClientInLobby(List<IClient> clients)
    {
        foreach (IClient clientInLobby in clients)
        {
            await clientInLobby.SendAsync(MessageFrameHelper.LobbyTimerUpdatedFrame(new TimerDto
            {
                Duration = 0,
                HasStarted = true
            }));
        }
    }
}
