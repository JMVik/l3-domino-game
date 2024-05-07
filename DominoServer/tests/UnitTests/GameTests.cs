using Domain;
using Domain.Game;

namespace UnitTests
{
    public class GameTests
    {
        [Fact]
        public void GetPlayerPossibleMovesSuccess()
        {
            List<GamePlayer> players = [new GamePlayer(new User(string.Empty, "José")), new GamePlayer(new User(string.Empty, "Jéso"))];
            Game game = new Game(0, players, 2002);
            game.DistributeDominoes();
            game.PlaceFirstDomino();
            game.NextTurn();
            game.DisplayGrid();
            List<GameMove> moves = game.GetPlayerPossibleMoves(game.PlayerPlaying);
            Check.That(moves.Count).IsStrictlyGreaterThan(0);
        }

        [Fact]
        public void CheckPlaceFirstDominoSuccess()
        {
            List<GamePlayer> players = [new GamePlayer(new User(string.Empty, "José")), new GamePlayer(new User(string.Empty, "Jéso"))];
            Game game = new Game(0, players, 2002);
            game.DistributeDominoes();
            game.PlaceFirstDomino();
            Check.That(game.PlayerPlaying.Hand.Count).IsEqualTo(6);
        }
    }
}
