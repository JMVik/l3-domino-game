using DominoCommon.com.domino.common.Scripts.Exceptions;
using Models;
namespace UnitTests;

public class GameTest
{
    //TODO check if needed
    /*[Fact]
    public void IdGame_Test()
    {
        
        Assert.Equal(0, game1.GetId());
        Assert.Equal(1, game2.GetId());
    }*/

    [Fact]
    public void scoreDistribution2Players_Test()
    {
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => game1.UpdateScore());
    }

    [Fact]
    public void scoreDistribution3Players_Test()
    {
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.PlayerRanking=-10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => game1.UpdateScore());
    }

    [Fact]
    public void scoreDistribution4Players_Test()
    {
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player3);
        game1.AddPlayerToGame(player4);
        Assert.Throws<InvalidRankingException>(() => game1.UpdateScore());
    }

    [Fact]
    public void AddPlayerToGame_Test()
    {
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.PlayerRanking = -10;
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidNumberOfPlayerException>(() => game1.AddPlayerToGame(player2));
    }

    [Fact]
    public void TwoPlayerRankedGame_Test()
    {
        //Ranked game with two player 
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); //3rd player has 10 000 points
        game1.AddPlayerToGame(player4); //4th player has 10 000 points
        //set rank manually
        player3.PlayerRanking=1; //player 3 is first he won 
        player4.PlayerRanking=2; //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(10110, player3.Level);
        Assert.Equal(9890, player4.Level);
    }

    [Fact]
    public void TwoPlayerUnrankedGame_Test()
    {
        //Ranked game with two player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); //3rd player has 10 000 points
        game1.AddPlayerToGame(player4); //4th player has 10 000 points
        //set rank manually
        player3.PlayerRanking = 1; //player 3 is first he won 
        player4.PlayerRanking = 2; //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player3.Level);
        Assert.Equal(10000, player4.Level);
    }

    [Fact]
    public void TwoPlayerTourneyGame_Test()
    {
        //Ranked game with two player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player3); //3rd player has 10 000 points
        game1.AddPlayerToGame(player4); //4th player has 10 000 points
        //set rank manually
        player3.PlayerRanking = 1; //player 3 is first he won 
        player4.PlayerRanking = 2; //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(11010, player3.Level);
        Assert.Equal(8990, player4.Level);
    }

    [Fact]
    public void ThreePlayerRankedGame_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10104, player1.Level);
        Assert.Equal(10005, player2.Level);
        Assert.Equal(9890, player3.Level);
    }

    [Fact]
    public void ThreePlayerUnrankedGame_Test()
    {
        //Unnranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(10000, player3.Level);
    }

    [Fact]
    public void ThreePlayerTourneyGame_Test()
    {
        //Tourney game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10959, player1.Level);
        Assert.Equal(10050, player2.Level);
        Assert.Equal(8990, player3.Level);
    }

    [Fact]
    public void FourPlayerRankedGame_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        game1.AddPlayerToGame(player4); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        player4.PlayerRanking = 4; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10110, player1.Level);
        Assert.Equal(10022, player2.Level);
        Assert.Equal(9978, player3.Level    );
        Assert.Equal(9890, player4.Level);
    }

    [Fact]
    public void FourPlayerUnrankedGame_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        game1.AddPlayerToGame(player4); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1   ; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        player4.PlayerRanking = 4; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player1.Level);
        Assert.Equal(10000, player2.Level);
        Assert.Equal(10000, player3.Level);
        Assert.Equal(10000, player4.Level);
    }

    [Fact]
    public void FourPlayerTourneyGame_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        game1.AddPlayerToGame(player4); //5th player has 10 000 points
        //set rank manually
        player1.PlayerRanking = 1; //player 3 is first he won 
        player2.PlayerRanking = 2; //player 4 is second he won 0 points
        player3.PlayerRanking = 3; //player 5 is second he won 0 points
        player4.PlayerRanking = 4; //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(11010, player1.Level);
        Assert.Equal(10202, player2.Level);
        Assert.Equal(9798, player3.Level);
        Assert.Equal(8990, player4.Level);
    }

    [Fact]
    public void Distribution4Players_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player4 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        game1.AddPlayerToGame(player4); //5th player has 10 000 points
        //set rank manually
        game1.StartGame();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(7, player3.Hand.PlayerHand.Count);
        Assert.Equal(7, player4.Hand.PlayerHand.Count);
        Assert.Empty(game1.GetGameBoard().GetDominoStack());
    }

    [Fact]
    public void Distribution3Players_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game1.AddPlayerToGame(player3); //5th player has 10 000 points
        //set rank manually
        game1.StartGame();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(7, player3.Hand.PlayerHand.Count);
        Assert.Equal(7, game1.GetGameBoard().GetDominoStack().Count);
    }

    [Fact]
    public void Distribution2Players_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        //set rank manually
        game1.DominoDistribution();
        Assert.Equal(7, player1.Hand.PlayerHand.Count);
        Assert.Equal(7, player2.Hand.PlayerHand.Count);
        Assert.Equal(14, game1.GetGameBoard().GetDominoStack().Count);
    }

    [Fact]
    public void SetCurrentPlayer_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.Tourney);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        //set rank manually
        game1.StartGame();
        int currentPlayer = 0;
        Assert.Equal(player1, game1.GetListOfPlayer()[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player2, game1.GetListOfPlayer()[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player1, game1.GetListOfPlayer()[currentPlayer]);
        game1.SetCurrentPlayer();
        currentPlayer = game1.GetCurrentPlayer();
        Assert.Equal(player2, game1.GetListOfPlayer()[currentPlayer]);
    }

    [Fact]
    public void InGameDoubleFirstPlayer_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("test", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        //set rank manually
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino3 = new Domino(6, 6);
        //we dont have a method to check if multiple domino have the same value
        //because when we generate the stack we wont have that
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino3);//player1 is suppose to start

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);//player1 is suppose to start

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.GetListOfPlayer()[firstPlayer].InGameId);
    }

    [Fact]
    public void InGameNoDoubleFirstPlayer_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("test", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        //set rank manually
        //Domino list
        Domino domino1 = new Domino(1, 2);
        Domino domino3 = new Domino(3, 6);
        //we dont have a method to check if multiple domino have the same value
        //because when we generate the stack we wont have that
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino1);
        player1.Hand.AddDominoToHand(domino3);//player1 is suppose to start

        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);//player1 is suppose to start

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.GetListOfPlayer()[firstPlayer].InGameId);
    }

    [Fact]
    public void TwoGameInGameNoDoubleFirstPlayer_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Game game2 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player3 = new Player("test", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("test", Player.Avatar.Avatar1, 10);
        game1.AddPlayerToGame(player1); //3rd player has 10 000 points
        game1.AddPlayerToGame(player2); //4th player has 10 000 points
        game2.AddPlayerToGame(player2); //3rd player has 10 000 points
        game2.AddPlayerToGame(player3); //4th player has 10 000 points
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
        player1.Hand.AddDominoToHand(domino2);//player1 is suppose to start in game 1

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
        player3.Hand.AddDominoToHand(domino3);//player3 is suppose to start in game 2 inGameId=1

        int firstPlayerGame1 = game1.FirstPlayerToPlay();
        int firstPlayerGame2 = game2.FirstPlayerToPlay();
        Assert.Equal(player1.InGameId, game1.GetListOfPlayer()[firstPlayerGame1].InGameId);
        Assert.Equal(player3.InGameId, game2.GetListOfPlayer()[firstPlayerGame2].InGameId);
    }

    [Fact]
    public void AllSevenCardsInOneHand_Test()
    {
        //Ranked game with three player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("test", Player.Avatar.Avatar1, 10);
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
        
        Assert.Throws<InvalidCardDistributionException>(() => game1.PlayerHasAll7Pieces());
        
    }

    [Fact]
    public void PlayerLowestScore_Test()
    {
        //Ranked game with two player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("Leonhard", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("Gottfried", Player.Avatar.Avatar1, 10);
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
        Assert.Equal(player2.InGameId, game1.LowestScore());
    }

    [Fact]
    public void Winner_Test()
    {
        // Two Cases: Blocked game and not blocked game
        // public int winner(Boolean blocked)
        //Ranked game with two player 
        Game game1 = new Game(Game.GameMode.UnRanked);
        Player player1 = new Player("Benoit", Player.Avatar.Avatar1, 23);
        Player player2 = new Player("Kurt", Player.Avatar.Avatar1, 23);
        game1.AddPlayerToGame(player1); 
        game1.AddPlayerToGame(player2); 
        
        //Domino list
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
        
        // Player 2's hand is empty, we will pretend we do not have a blocked game
        // Player 2 ought to be the winner then
        
        Assert.Equal(player2.InGameId, game1.winner(false));
        
        // We then add cards to the hand of player2, he has got a lower amount of points, so, if the game
        // is blocked, he should win
        
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);
        player2.Hand.AddDominoToHand(domino1);

        Assert.Equal(player2.InGameId, game1.winner(true));
        
        // Further Elaborate
        
    }


}

