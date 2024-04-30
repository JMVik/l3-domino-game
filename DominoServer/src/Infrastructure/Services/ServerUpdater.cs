using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Game;
using Application.Messages.Commands.Lobby;
using Application.Messages.Queries;

using Domain.Game;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

namespace Infrastructure.Services;

public class ServerUpdater(IMessageDispatcher dispatcher)
{
    private TimeSpan timeElapsedForLobby;
    private TimeSpan timeElapsedForGame;

    public async Task UpdateAsync(TimeSpan deltaTime)
    {
        timeElapsedForLobby += deltaTime;
        timeElapsedForGame += deltaTime;

        await CheckForTimerInLobbies();
        await CheckForTimerInGames();
    }

    private async Task CheckForTimerInLobbies()
    {
        if (timeElapsedForLobby.TotalSeconds < 1)
        {
            return;
        }

        List<int> lobbiesWithTimerExpired = await dispatcher.Dispatch(new UpdateLobbyTimerCommand
        {
            TimeElapsed = (int)timeElapsedForLobby.TotalSeconds
        });

        timeElapsedForLobby -= new TimeSpan(0, 0, (int)timeElapsedForLobby.TotalSeconds);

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

    private async Task CheckForTimerInGames()
    {
        if (timeElapsedForGame.TotalSeconds < 1)
        {
            return;
        }

        List<int> gamesWithTimerExpired = await dispatcher.Dispatch(new UpdateGameTimerCommand
        {
            TimeElapsed = (int)timeElapsedForGame.TotalSeconds
        });

        timeElapsedForGame -= new TimeSpan(0, 0, (int)timeElapsedForGame.TotalSeconds);

        foreach (int gameId in gamesWithTimerExpired)
        {
            List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery
            {
                GameId = gameId
            });
            
            Game game = await dispatcher.Dispatch(new GameStartingCommand
            {
                GameId = gameId
            });

            await SendHandsToPlayers(clientsInGame, game);
            await SendPlayerPlayingToPlayers(clientsInGame, game);
        }
    }

    private static async Task SendHandsToPlayers(List<IClient> clientsInGame, Game game)
    {
        foreach (GamePlayer player in game.Players)
        {
            IClient clientForPlayer = clientsInGame.First(c => c.User!.Id == player.Id);
            await clientForPlayer.SendAsync(MessageFrameHelper.DominoDistributionFrame(new HandDto
            {
                Dominoes = player.Hand.Select(d => new DominoDto
                {
                    Side1 = d.Side1,
                    Side2 = d.Side2,
                }).ToList()
            }));
        }
    }

    private static async Task SendPlayerPlayingToPlayers(List<IClient> clientsInGame, Game game)
    {
        foreach (IClient client in clientsInGame)
        {
            await client.SendAsync(MessageFrameHelper.ChangePlayerTurnFrame(new PlayerTurnDto
            {
                IdUserPlaying = game.PlayerPlaying.Id
            }));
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
