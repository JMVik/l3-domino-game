using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Game;
using Application.Messages.Queries;

using Domain.Game;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

namespace Infrastructure.Services.ServerUpdate;

public class GameServerUpdater(IMessageDispatcher dispatcher)
{
    private TimeSpan timeElapsedForGame;

    public async Task UpdateAsync(TimeSpan deltaTime)
    {
        timeElapsedForGame += deltaTime;

        await CheckForTimerInGames();
    }

    private async Task CheckForTimerInGames()
    {
        if (timeElapsedForGame.TotalSeconds < 1)
        {
            return;
        }

        List<int> gamesWithTimerExpired = await dispatcher.Dispatch(new UpdateGameTimerCommand((int)timeElapsedForGame.TotalSeconds));

        timeElapsedForGame -= new TimeSpan(0, 0, (int)timeElapsedForGame.TotalSeconds);

        foreach (int gameId in gamesWithTimerExpired)
        {
            List<IClient> clientsInGame = await dispatcher.Dispatch(new GetAllClientsForGameQuery(gameId));
            Game game = await dispatcher.Dispatch(new GameStartingCommand(gameId));
            await SendHandsToPlayers(clientsInGame, game);

            await Task.Delay(1000); // We wait a bit before continuing

            game = await dispatcher.Dispatch(new GamePlaceFirstDominoCommand(gameId));
            await SendPlayerActionToPlayers(clientsInGame, game);
            await SendPlayerPlayingToPlayers(clientsInGame, game);
            await SendPossibleMoves(clientsInGame.First(c => c.Id == game.PlayerPlaying.Id), game);
        }
    }

    private static async Task SendPossibleMoves(IClient client, Game game)
    {
        PossibleMovesDto dto = new()
        {
            Moves = game.GetPlayerPossibleMoves(game.PlayerPlaying).Select(p => new MovesDto
            {
                Col = p.Col,
                Row = p.Row,
                Orientation = p.Orientation,
                Domino = new DominoDto
                {
                    Side1 = p.Domino.Side1,
                    Side2 = p.Domino.Side2,
                },
                PlayerId = p.PlayerId
            }).ToList()
        };
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.PossibleMovesFrame(dto)));
    }

    private static async Task SendPlayerActionToPlayers(List<IClient> clientsInGame, Game game)
    {
        //TODO: préciser quel type de mouvement a été fait
        PlayerPlayDto dto = new()
        {
            IdUserPlayed = game.LastGameMove.PlayerId,
            PlayActionType = PlayActionType.PlaceDomino,
            Moves = new MovesDto
            {
                Domino = new DominoDto
                {
                    Side1 = game.LastGameMove.Domino.Side1,
                    Side2 = game.LastGameMove.Domino.Side2
                },
                Col = game.LastGameMove.Col,
                Row = game.LastGameMove.Row,
                Orientation = game.LastGameMove.Orientation,
                PlayerId = game.LastGameMove.PlayerId
            }
        };
        foreach (IClient client in clientsInGame)
        {
            await client.SendAsync(new NetworkFrame(MessageFrameBuilder.PlayerPlaysFrame(dto)));
        }
    }

    private static async Task SendHandsToPlayers(List<IClient> clientsInGame, Game game)
    {
        foreach (GamePlayer player in game.Players)
        {
            IClient clientForPlayer = clientsInGame.First(c => c.User!.Id == player.Id);
            await clientForPlayer.SendAsync(new NetworkFrame(MessageFrameBuilder.DominoDistributionFrame(new HandDto
            {
                Dominoes = player.Hand.Select(d => new DominoDto
                {
                    Side1 = d.Side1,
                    Side2 = d.Side2,
                }).ToList()
            })));
        }
    }

    private static async Task SendPlayerPlayingToPlayers(List<IClient> clientsInGame, Game game)
    {
        foreach (IClient client in clientsInGame)
        {
            await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ChangePlayerTurnFrame(new PlayerTurnDto
            {
                IdUserPlaying = game.PlayerPlaying.Id
            })));
        }
    }
}
