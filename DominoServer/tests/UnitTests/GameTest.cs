using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Models;
using Models;
namespace UnitTests;

public class GameTest
{
    [Fact]
    public void scoreDistribution2PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));
    }

    [Fact]
    public void scoreDistribution3PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        player1.PlayerRanking=-10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));
    }

    [Fact]
    public void scoreDistribution4PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player3);
        game1.AddPlayerToGame(player4);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));
    }

    [Fact]
    public void AddPlayerToGame_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidNumberOfPlayerException>(() => game1.AddPlayerToGame(player2));
    }

    [Fact]
    public void TwoPlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        player3.PlayerRanking=1; 
        player4.PlayerRanking=2; 
        Bet.UpdateScore(game1);
        Assert.Equal(10110, player3.Level);
        Assert.Equal(9890, player4.Level);
    }

    [Fact]
    public void TwoPlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4);
        player3.PlayerRanking = 1;  
        player4.PlayerRanking = 2; 
        Bet.UpdateScore(game1);
        Assert.Equal(10000, player3.Level);
        Assert.Equal(10000, player4.Level);
    }

    [Fact]
    public void TwoPlayerTourneyGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        //set rank manually
        player3.PlayerRanking = 1; 
        player4.PlayerRanking = 2; 
        Bet.UpdateScore(game1);
        Assert.Equal(11010, player3.Level);
        Assert.Equal(8990, player4.Level);
    }

    [Fact]
    public void ThreePlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        player1.PlayerRanking = 1; 
        player2.PlayerRanking = 2;
        player3.PlayerRanking = 3;
        Bet.UpdateScore(game1);
        Assert.Equal(10110, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(9890, player3.Level);
    }

    [Fact]
    public void ThreePlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player3); 
        player1.PlayerRanking = 1; 
        player2.PlayerRanking = 2; 
        player3.PlayerRanking = 3; 
        Bet.UpdateScore(game1);
        Assert.Equal(10000, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(10000, player3.Level);
    }

    [Fact]
    public void ThreePlayerTourneyGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        player1.PlayerRanking = 1; 
        player2.PlayerRanking = 2; 
        player3.PlayerRanking = 3; 
        Bet.UpdateScore(game1);
        Assert.Equal(11010, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(8990, player3.Level);
    }

    [Fact]
    public void FourPlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        player1.PlayerRanking = 1; 
        player2.PlayerRanking = 2; 
        player3.PlayerRanking = 3; 
        player4.PlayerRanking = 4; 
        Bet.UpdateScore(game1);
        Assert.Equal(10110, player1.Level);
        Assert.Equal(10036, player2.Level);
        Assert.Equal(9963, player3.Level    );
        Assert.Equal(9890, player4.Level);
    }

    [Fact]
    public void FourPlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        player1.PlayerRanking = 1   ; 
        player2.PlayerRanking = 2; 
        player3.PlayerRanking = 3; 
        player4.PlayerRanking = 4;
        Bet.UpdateScore(game1);
        Assert.Equal(10000, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(10000, player3.Level);
        Assert.Equal(10000, player4.Level);
    }

    [Fact]
    public void FourPlayerTourneyGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        player1.PlayerRanking = 1; 
        player2.PlayerRanking = 2;
        player3.PlayerRanking = 3; 
        player4.PlayerRanking = 4; 
        Bet.UpdateScore(game1);
        Assert.Equal(11010, player1.Level);
        Assert.Equal(10336, player2.Level);
        Assert.Equal(9663, player3.Level);
        Assert.Equal(8990, player4.Level);
    }

    [Fact]
    public void Distribution4Players_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3);
        game1.AddPlayerToGame(player4); 
        game1.StartGame();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(7, player3.Hand.PlayerHand.Count);
        Assert.Equal(7, player4.Hand.PlayerHand.Count);
        Assert.Empty(game1.Gameboard.DominoStack);
    }

    [Fact]
    public void Distribution3Players_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        game1.StartGame();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(7, player3.Hand.PlayerHand.Count);
        Assert.Equal(7, game1.Gameboard.DominoStack.Count);
    }

    [Fact]
    public void Distribution2Players_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.DominoDistribution();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(14, game1.Gameboard.DominoStack.Count);
    }

    [Fact]
    public void SetCurrentPlayer_Test()
    {
        Game game1 = new Game(GameMode.Tourney);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.StartGame();
        int currentPlayer = 0;
        Assert.Equal(player1, game1.ListOfPlayer[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player2, game1.ListOfPlayer[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player1, game1.ListOfPlayer[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player2, game1.ListOfPlayer[currentPlayer]);
    }

    [Fact]
    public void InGameDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("test", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        Domino domino1 = new Domino(1, 2);
        Domino domino3 = new Domino(6, 6);
        Domino domino2 = new Domino(1, 1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino3);

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino2);

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.ListOfPlayer[firstPlayer].InGameId);
    }

    [Fact]
    public void InGameNoDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player2 = new Player("test", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2); 
        Domino domino1 = new Domino(1, 2);
        Domino domino3 = new Domino(3, 6);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino3);

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.ListOfPlayer[firstPlayer].InGameId);
    }

    [Fact]
    public void TwoGameInGameNoDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Game game2 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias", Avatar.Avatar1, 10);
        Player player3 = new Player("test", Avatar.Avatar1, 10);
        Player player2 = new Player("test", Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game2.AddPlayerToGame(player2); 
        game2.AddPlayerToGame(player3); 
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(6, 6);
        Domino domino3 = new Domino(3, 6);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);

        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino1);
        player3.Hand.AddDominoToHand(domino3);

        int firstPlayerGame1 = game1.FirstPlayerToPlay();
        int firstPlayerGame2 = game2.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.ListOfPlayer[firstPlayerGame1].InGameId);
        Assert.Equal(player3.InGameId, game2.ListOfPlayer[firstPlayerGame2].InGameId);
    }


}

