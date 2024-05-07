using Domain;
using Domain.Game;

namespace UnitTests;

public class GameTests
{
    [Fact]
    public void GetPlayerPossibleMovesSuccess()
    {
        Game game = new(0, GetPlayersList(), 2002);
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
        Game game = new Game(0, GetPlayersList(), 2002);
        game.DistributeDominoes();
        game.PlaceFirstDomino();
        Check.That(game.PlayerPlaying.Hand.Count).IsEqualTo(6);
    }

    private static List<GamePlayer> GetPlayersList()
    {
        return
        [
            new GamePlayer(new User(string.Empty, "José"))
            {
                Id = 0
            },

            new GamePlayer(new User(string.Empty, "Jéso"))
            {
                Id = 1
            }
        ];
    }
}
