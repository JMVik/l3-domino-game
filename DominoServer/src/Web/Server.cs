using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Lobby;
using Application.Messages.Queries;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using Infrastructure.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Web;

public class Server
{
    private readonly int port;
    private readonly ILogger<Server> logger;
    private readonly ITcpServer tcpServer;
    private readonly IClientManager clientManager;
    private readonly IMessageDispatcher dispatcher;
    private readonly IChronometer chronometer;
    private TimeSpan timeElapsed;

    public Server(IServiceProvider provider, int port, int maxClients)
    {
        this.port = port;
        tcpServer = provider.GetRequiredService<ITcpServer>();
        logger = provider.GetRequiredService<ILogger<Server>>();
        clientManager = provider.GetRequiredService<IClientManager>();
        dispatcher = provider.GetRequiredService<IMessageDispatcher>();
        chronometer = provider.GetRequiredService<IChronometer>();
        clientManager.ConfigureMaxClients(maxClients);
        provider.GetRequiredService<MessageFrameHandlers>().RegisterHandlers();
    }

    public async Task StartAsync(CancellationToken token)
    {
        tcpServer.StartListening(port);
        logger.LogInformation("Server listening on {port}", port);

        while (tcpServer.Running(token))
        {
            chronometer.StartFrame();

            await CheckForNewClientsAsync();
            await UpdateAsync();

            chronometer.EndFrame();
            TimeSpan time = chronometer.GetTimedElapsed();
            timeElapsed += time;
            Console.WriteLine("Coucou");
        }
    }

    private async Task UpdateAsync()
    {
        if (timeElapsed.Seconds < 1)
        {
            return;
        }
        
        timeElapsed = TimeSpan.Zero;

        List<int> lobbiesWithTimerExpired = await dispatcher.Dispatch(new UpdateTimerCommand
        {
            TimeElapsed = timeElapsed.Seconds
        });

        foreach (int lobbyId in lobbiesWithTimerExpired)
        {
            List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForLobbyQuery
            {
                LobbyId = lobbyId
            });
            // A refactorer
            ResponseObjectDto<bool> response = new()
            {
                Object = true
            };
            foreach (IClient clientInLobby in clients)
            {
                await clientInLobby.SendAsync(MessageFrameHelper.ResponseFrame(response));
            }
        }
    }

    private async Task CheckForNewClientsAsync()
    {
        await Task.Delay(1); // Magic but needed for a test

        if (!tcpServer.ClientWantsToConnect()) return;

        if (clientManager.HasEnoughSpaceForAnotherClient())
        {
            clientManager.HandleNewClient(await tcpServer.AcceptClientAsync());
            logger.LogInformation("New client connected");
        }
        else
        {
            await tcpServer.RejectConnectionAsync();
        }
    }
}
