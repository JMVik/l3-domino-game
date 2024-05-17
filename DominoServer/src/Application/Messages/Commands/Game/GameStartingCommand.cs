using Application.Common;
using Application.Interfaces.Managers;
using DominoCommon.com.domino.common.Scripts.Enums;

namespace Application.Messages.Commands.Game;

using Application.Interfaces.Repositories;
using Domain.Game;

public class GameStartingCommand(int gameId) : ICommand<Game>
{
    public int GameId { get; set; } = gameId;
}

public class GameStartingCommandHandler(IGameManager gameManager, IUserRepository userRepository) : ICommandHandler<GameStartingCommand, Game>
{
    public Task<Game> Handle(GameStartingCommand request, CancellationToken cancellationToken)
    {
        Game game = gameManager.GetById(request.GameId);
        if (game.Mode == GameMode.Ranked)
        {
            game.CalculateTotalBet();
            foreach (GamePlayer player in game.Players)
            {
                // appel bdd mise à jour score
                userRepository.UpdateScore(player, player.Score - player.Bet);
            }
        }
        game.DistributeDominoes();
        game.StartTimer.HasStarted = false;
        return Task.FromResult(game);
    }
}
