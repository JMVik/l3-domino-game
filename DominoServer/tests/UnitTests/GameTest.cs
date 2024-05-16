using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Models;
namespace UnitTests;

public class GameTest
{
    [Fact]
    public void scoreDistribution2PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));

        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void scoreDistribution3PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3", PlayerAvatar.Avatar1, 10);
        player1.PlayerRanking=-10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void scoreDistribution4PlayersException_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3", PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias4", PlayerAvatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player3);
        game1.AddPlayerToGame(player4);
        Assert.Throws<InvalidRankingException>(() => Bet.UpdateScore(game1));
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void AddPlayerToGame_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidNumberOfPlayerException>(() => game1.AddPlayerToGame(player2));
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void TwoPlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player3 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        player3.PlayerRanking=1; 
        player4.PlayerRanking=2; 
        Bet.UpdateScore(game1);
        Assert.Equal(10110, player3.Level);
        Assert.Equal(9890, player4.Level);
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void TwoPlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player3 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4);
        player3.PlayerRanking = 1;  
        player4.PlayerRanking = 2; 
        Bet.UpdateScore(game1);
        Assert.Equal(10000, player3.Level);
        Assert.Equal(10000, player4.Level);
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void TwoPlayerTourneyGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Tournament);
        Player player3 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); 
        game1.AddPlayerToGame(player4); 
        //set rank manually
        player3.PlayerRanking = 1; 
        player4.PlayerRanking = 2; 
        Bet.UpdateScore(game1);
        Assert.Equal(11010, player3.Level);
        Assert.Equal(8990, player4.Level);
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void ThreePlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias", PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2", PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3", PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void ThreePlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3",PlayerAvatar.Avatar1, 10);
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
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void FourPlayerRankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Ranked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3",PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias4",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void FourPlayerUnrankedGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias22",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias23",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias24",PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias25",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void FourPlayerTourneyGameScoreUpdate_Test()
    {
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias26",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias27",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias28",PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias29",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void Distribution4Players_Test()
    {
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3",PlayerAvatar.Avatar1, 10);
        Player player4 = new Player("elias4",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void Distribution3Players_Test()
    {
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("elias3",PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.AddPlayerToGame(player3); 
        game1.StartGame();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(7, player3.Hand.PlayerHand.Count);
        Assert.Equal(7, game1.Gameboard.DominoStack.Count);
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void Distribution2Players_Test()
    {
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.DominoDistribution();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(14, game1.Gameboard.DominoStack.Count);
        
        Game.RegisteredLogins.Clear();
    }

    [Fact(Skip="Need fix")]
    public void SetCurrentPlayer_Test()
    {
        Game.RegisteredLogins.Clear();
        Game game1 = new Game(GameMode.Tournament);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("elias2",PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        game1.StartGame();
        Domino six = new Domino(6, 6);
        Domino domino1 = new Domino(1, 2);
        
        player1.Hand.AddDominoToHand(six);
        
        for(int i = 0; i < 6; i++) player1.Hand.AddDominoToHand(domino1); 
        
        for(int i = 0; i < 7; i++) player2.Hand.AddDominoToHand(domino1);
        
        Assert.Equal(player1.InGameId, game1.ListOfPlayer[game1.CurrentPlayer].InGameId);
        game1.SetCurrentPlayer();
  
        Assert.Equal(player2.InGameId, game1.ListOfPlayer[game1.CurrentPlayer].InGameId);
        game1.SetCurrentPlayer();
        Assert.Equal(player1.InGameId, game1.ListOfPlayer[game1.CurrentPlayer].InGameId);
       
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void InGameDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("test",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }
    [Fact]
    public void PlayerBlocked_Test()
    {
        // Function to call n times for n players in a game to determine whether the game is blocked
        // And to verify the game stack also
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(3, 4);
        
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        
        game1.Gameboard.DominoStack.Clear();
        
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);

        for (int i = 0; i < 7; i++)
        {
            // game1.Gameboard.AddDominoToGameBoard(domino1,PlacementSide.Left); //TODO : Check position
            game1.Gameboard.AddDominoToGameBoard(domino1,PlacementSide.Left);
            player1.Hand.RemoveDominoFromHand(domino1);
            player1.Hand.AddDominoToHand(domino2);
        }
        
        // Now player 1 and 2 have no valid cards to play and the game is supposed to be blocked
        
        Assert.True(game1.PlayerBlocked());
        
        Game.RegisteredLogins.Clear();
        
    }

    [Fact]
    public void InGameNoDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("test",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void TwoGameInGameNoDoubleFirstPlayer_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Game game2 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player3 = new Player("test",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("test2",PlayerAvatar.Avatar1, 10);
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
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void AllSevenCardsInOneHand_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("elias",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("test",PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        //set rank manually
        //Domino list
        Domino domino1 = new Domino(1, 0);
        Domino domino2 = new Domino(1, 1);
        Domino domino3 = new Domino(1, 2);
        Domino domino4 = new Domino(1, 3);
        Domino domino5 = new Domino(1, 4);
        Domino domino6 = new Domino(1, 5);
        Domino domino7 = new Domino(1, 6);

        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino4);
        player1.Hand.AddDominoToHand(domino5);
        player1.Hand.AddDominoToHand(domino6);
        player1.Hand.AddDominoToHand(domino7);//player1 is suppose to start in game 1
        
        Assert.True(game1.PlayerHasAll7Pieces());
        
        Game.RegisteredLogins.Clear();
        
    }

    [Fact]
    public void PlayerLowestScore_Test()
    {
        //Ranked game with two player 
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Leonhard",PlayerAvatar.Avatar1, 10);
        Player player2 = new Player("Gottfried",PlayerAvatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        //set rank manually
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(6, 6);
        Domino domino3 = new Domino(3, 6);
        //we dont have a method to check if multiple domino have the same value
        //because when we generate the stack we wont have that
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        
        // Player one has to have 30 points

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino3);
        
        // Player two has to have 27 points
        
        // Player two should start
        Assert.Equal(player2.InGameId, game1.PlayerWithLowestTotalPointInHand()[0]);
        
        Game.RegisteredLogins.Clear();
    }

    //[Fact(Skip="Need fix")]
    [Fact]
    public void Winner_Test()
    {
        // Two Cases: Blocked game and not blocked game
        // public int winner
        //Ranked game with two player 
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list for player 1
        Domino domino1 = new Domino(5, 6);
        Domino domino2 = new Domino(6, 6);
        Domino domino3 = new Domino(1, 1);
        Domino domino4 = new Domino(3, 2);
        Domino domino5 = new Domino(1, 5);
        
        // Domino list for player 2

        Domino domino6 = new Domino(6, 1);
        Domino domino7 = new Domino(3, 1);
        Domino domino8 = new Domino(2, 1);
        Domino domino9 = new Domino(5, 4);

        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino4);
        player1.Hand.AddDominoToHand(domino5);
        
        player2.Hand.AddDominoToHand(domino6);
        player2.Hand.AddDominoToHand(domino7);
        player2.Hand.AddDominoToHand(domino8);
        player2.Hand.AddDominoToHand(domino9);
        

        //We add a domino to the gameboard to block the game 
        Assert.Equal(player1.InGameId, game1.CurrentPlayer);
//        game1.DominoPlayed(domino2, PlacementSide.Right); 
        game1.FirstDomino(domino2); // player 1
        Assert.Equal(player2.InGameId, game1.CurrentPlayer);
        game1.DominoPlayed(domino6, PlacementSide.Right); // player 2
        game1.DominoPlayed(domino3, PlacementSide.Right); // player 1
        game1.DominoPlayed(domino7, PlacementSide.Right); // player 2
        game1.DominoPlayed(domino4, PlacementSide.Right); // player 1
        game1.DominoPlayed(domino8, PlacementSide.Right); // player 2
        game1.DominoPlayed(domino5, PlacementSide.Right); // player 1
        game1.DominoPlayed(domino9, PlacementSide.Right); // player 2
//        game1.DominoPlayed(domino1, PlacementSide.Left); // player 1

       // Assert.Equal(player1.InGameId, game1.FindWinner()); //player 1 is supposed to win
        
        // Further Elaborate
        Game.RegisteredLogins.Clear();
        
    }

    [Fact]
    public void BlockedGame_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(3, 4);
        
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        
        game1.Gameboard.DominoStack.Clear();
        
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino2);

        for (int i = 0; i < 7; i++)
        {
            // game1.Gameboard.AddDominoToGameBoard(domino1,PlacementSide.Left); //TODO : Check position
            game1.Gameboard.AddDominoToGameBoard(domino1,PlacementSide.Left);
            player1.Hand.RemoveDominoFromHand(domino1);
            player1.Hand.AddDominoToHand(domino2);
        }
        
        // Now player 1 and 2 have no valid cards to play and the game is supposed to be blocked
        
        Assert.True(game1.IsBlocked());
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void Tie_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(3, 4);
        
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        
        game1.Gameboard.DominoStack.Clear();
        
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        
    

        // Get the list of player IDs with the lowest total points in hand
        List<int> idList = game1.PlayerWithLowestTotalPointInHand();

        // Assert that both players are in the list
        Assert.Contains(player1.InGameId, idList);
        Assert.Contains(player2.InGameId, idList);

        // Ensure that the list contains only two players
        Assert.Equal(2, idList.Count);

        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void EndGame_Test()
    {
        Game game = new Game(GameMode.UnRanked);
        
        // Add some players to the game
        Player player1 = new Player("Benoit", PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt", PlayerAvatar.Avatar1, 21);
        game.AddPlayerToGame(player1);
        game.AddPlayerToGame(player2);
        
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino2 = new Domino(3, 4);

        for (int i = 0; i < 7; i++)
        {
            player1.Hand.AddDominoToHand(domino1);
            player2.Hand.AddDominoToHand(domino2);
        }

        player1.PlayerRanking = 1;
        player2.PlayerRanking = 1;

        // Act
        game.EndGame();

        // Assert
        Assert.False(game.isRunning); // Check if the game is no longer running
        Assert.Empty(game.ListOfPlayer); // Check if the list of players is empty
        Assert.Null(game.Gameboard); // Check if the Gameboard attribute is null
        
        Game.RegisteredLogins.Clear();
        Assert.Empty(Game.RegisteredLogins);
        
    }
    
    [Fact]
    public void ValidPlacementRight_Test()
    {
        // Two Cases: Blocked game and not blocked game
        // public int winner
        //Ranked game with two player 
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 0);
        Domino domino2 = new Domino(6, 4);
        Domino domino3 = new Domino(5, 5);

        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        
        game1.Gameboard.ListOfPlayedDomino.Add(domino1);
        player1.Hand.PlayerHand.Remove(domino1);
        
        // Only valid placements are 1, 1
        
        // verify for exceptions
        Assert.Throws<InvalidPieceException>(() => game1.DominoPlayed(domino2, PlacementSide.Right));
        
        Game.RegisteredLogins.Clear();
    }
    
    [Fact]
    public void ValidPlacementLeft_Test()
    {
        // Two Cases: Blocked game and not blocked game
        // public int winner
        //Ranked game with two player 
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 1);
        Domino domino2 = new Domino(6, 6);
        Domino domino3 = new Domino(5, 5);

        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino2);
        player1.Hand.AddDominoToHand(domino1);
        
        game1.Gameboard.ListOfPlayedDomino.Add(domino1);
        player1.Hand.PlayerHand.Remove(domino1);
        
        // Only valid placements are 1, 1
        
        // verify for exceptions
        Assert.Throws<InvalidPieceException>(() => game1.DominoPlayed(domino2, PlacementSide.Left));
        
        Game.RegisteredLogins.Clear();
    }
    
    // Tests for compare domino
    [Fact]
    public void CompareDomino_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(1, 1);
        Domino domino2 = new Domino(6, 6);
        Domino domino3 = new Domino(3, 2);
        Domino domino4 = new Domino(1, 1);
        Domino domino5 = new Domino(2, 3);
        
        Assert.False(Game.CompareDomino(domino1, domino2));
        Assert.True(Game.CompareDomino(domino1, domino1));
        Assert.True(Game.CompareDomino(domino3, domino5));
        Assert.False(domino1 == domino4);
        Game.RegisteredLogins.Clear();
    }
    
    // Test for the minimum players in a game (Start Game)
    // InvalidNumberOfPlayerException
    [Fact]
    public void InvalidNumberofPlayers_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        
        Assert.Throws<InvalidNumberOfPlayerException>(() => game1.StartGame());
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void Flip_Test()
    {
        Domino domino1 = new Domino(2, 3);
        Domino domino2 = new Domino(3, 2);

        
        domino1.Flip();
        
        Assert.True(domino1.Side1 == domino2.Side1 && domino1.Side2 == domino2.Side2);
        
    }
    
    // Test for forbidden values in Domino
    [Fact]
    public void ForbiddenValues_Test()
    {
        Assert.Throws<InvalidPieceException>(() => new Domino(7, 2));
        Assert.Throws<InvalidPieceException>(() => new Domino(6, -1));
        Assert.Throws<InvalidPieceException>(() => new Domino(7, -1));
        Assert.Throws<InvalidPieceException>(() => new Domino(-1, -1));
    }

    [Fact]
    public void DominoPlayed_Test()
    {
        Game game1 = new Game(GameMode.UnRanked);
        Player player1 = new Player("Benoit",PlayerAvatar.Avatar1, 23);
        Player player2 = new Player("Kurt",PlayerAvatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
        Domino domino1 = new Domino(2, 1);
        Domino domino2 = new Domino(2, 1);
        Domino domino3 = new Domino(3, 5);

        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino3);
        player1.Hand.AddDominoToHand(domino3);
        
        player2.Hand.AddDominoToHand(domino2);
        player2.Hand.AddDominoToHand(domino3);
        player2.Hand.AddDominoToHand(domino3);
        player2.Hand.AddDominoToHand(domino3);
        player2.Hand.AddDominoToHand(domino3);
        player2.Hand.AddDominoToHand(domino3);
        player2.Hand.AddDominoToHand(domino3);
        
        // Replace by function
        //game1.Gameboard.ListOfPlayedDomino.Add(domino1);
        //player1.Hand.PlayerHand.Remove(domino1);
        game1.FirstDomino(domino1);
        
        

        game1.DominoPlayed(domino2, PlacementSide.Right);
        // Only valid placements are 1, 1
        
        // verify for exceptions
        Assert.Throws<InvalidPieceException>(() => game1.DominoPlayed(domino3, PlacementSide.Right));
        
        Game.RegisteredLogins.Clear();
    }

    [Fact]
    public void IHM_AddDominoTest()
    {
        // TODO: Verify the domino is on the Gameboard and not in the current player's hand anymore
        /* public void AddDominoToGameboardIHM(Domino dominoPlayed, PlacementSide side)
        {
            Gameboard.AddDominoToGameBoard(dominoPlayed, side);
            ListOfPlayer[CurrentPlayer].Hand.PlayerHand.Remove(dominoPlayed);
        }*/
        
    }

}