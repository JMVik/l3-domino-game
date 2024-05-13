using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Game;
using Application.Messages.Queries.Game;

using Domain.Game;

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

            List<MessageFrame> framesToBeSendedToAllClients =
            [
                MessageFrameBuilder.PlayerPlaysFrame(DtoBuilder.GetPlayerPlayPlaceDominoDto(game)),
                MessageFrameBuilder.ChangePlayerTurnFrame(DtoBuilder.GetPlayerTurnDto(game.PlayerPlaying.Id)),
                MessageFrameBuilder.NumberOfDominoPerPlayerFrame(DtoBuilder.GetNumberOfDominoPerPlayerDto(game.GetNumberOfDominoAllPlayer()))
            ];

            foreach (IClient clientInGame in clientsInGame)
            {
                await clientInGame.SendAsync(new NetworkFrame(framesToBeSendedToAllClients));
            }

            IClient clientPlaying = clientsInGame.First(c => c.User!.Id == game.PlayerPlaying.Id);
            await clientPlaying.SendAsync(new NetworkFrame(MessageFrameBuilder.PossibleMovesFrame(DtoBuilder.GetPlayerPossibleMovesDto(game))));
        }
    }

    private static async Task SendHandsToPlayers(List<IClient> clientsInGame, Game game)
    {
        foreach (GamePlayer player in game.Players)
        {
            IClient clientForPlayer = clientsInGame.First(c => c.User!.Id == player.Id);
            await clientForPlayer.SendAsync(new NetworkFrame(MessageFrameBuilder.DominoDistributionFrame(DtoBuilder.GetHandDto(player))));
        }
    }
}
