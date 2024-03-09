using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using DominoCommon.com.domino.common.Scripts.Exceptions;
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
        player1.SetRanking(-10);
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
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRanking(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankingException>(() => game1.UpdateScore());
    }

    [Fact]
    public void scoreDistribution4Players_Test()
    {
        Game game1 = new Game(Game.GameMode.Ranked);
        Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
        Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRanking(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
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
        player1.SetRanking(-10);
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
        player3.SetRanking(1); //player 3 is first he won 
        player4.SetRanking(2); //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(10110, player3.GetLevel());
        Assert.Equal(9890, player4.GetLevel());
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
        player3.SetRanking(1); //player 3 is first he won 
        player4.SetRanking(2); //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player3.GetLevel());
        Assert.Equal(10000, player4.GetLevel());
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
        player3.SetRanking(1); //player 3 is first he won 
        player4.SetRanking(2); //player 4 is last he won 0 points
        game1.UpdateScore();
        Assert.Equal(11010, player3.GetLevel());
        Assert.Equal(8990, player4.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10104, player1.GetLevel());
        Assert.Equal(10005, player2.GetLevel());
        Assert.Equal(9890, player3.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player1.GetLevel());
        Assert.Equal(10000, player2.GetLevel());
        Assert.Equal(10000, player3.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10959, player1.GetLevel());
        Assert.Equal(10050, player2.GetLevel());
        Assert.Equal(8990, player3.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        player4.SetRanking(4); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10110, player1.GetLevel());
        Assert.Equal(10022, player2.GetLevel());
        Assert.Equal(9978, player3.GetLevel());
        Assert.Equal(9890, player4.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        player4.SetRanking(4); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(10000, player1.GetLevel());
        Assert.Equal(10000, player2.GetLevel());
        Assert.Equal(10000, player3.GetLevel());
        Assert.Equal(10000, player4.GetLevel());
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
        player1.SetRanking(1); //player 3 is first he won 
        player2.SetRanking(2); //player 4 is second he won 0 points
        player3.SetRanking(3); //player 5 is second he won 0 points
        player4.SetRanking(4); //player 5 is second he won 0 points
        game1.UpdateScore();
        Assert.Equal(11010, player1.GetLevel());
        Assert.Equal(10202, player2.GetLevel());
        Assert.Equal(9798, player3.GetLevel());
        Assert.Equal(8990, player4.GetLevel());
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
        Assert.Equal(7, player1.GetHand().GetHand().Count);
        Assert.Equal(7, player2.GetHand().GetHand().Count);
        Assert.Equal(7, player3.GetHand().GetHand().Count);
        Assert.Equal(7, player4.GetHand().GetHand().Count);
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
        Assert.Equal(7, player1.GetHand().GetHand().Count);
        Assert.Equal(7, player2.GetHand().GetHand().Count);
        Assert.Equal(7, player3.GetHand().GetHand().Count);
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
        Assert.Equal(7, player1.GetHand().GetHand().Count);
        Assert.Equal(7, player2.GetHand().GetHand().Count);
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
        Domino domino1=new Domino(1,2);
        Domino domino3 = new Domino(6, 6);
        //we dont have a method to check if multiple domino have the same value
        //because when we generate the stack we wont have that
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino3);//player1 is suppose to start

        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);//player1 is suppose to start

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.GetInGameId(), game1.GetListOfPlayer()[firstPlayer].GetInGameId());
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
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino3);//player1 is suppose to start

        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);//player1 is suppose to start

        int firstPlayer = game1.FirstPlayerToPlay();
        Assert.Equal(player1.GetInGameId(), game1.GetListOfPlayer()[firstPlayer].GetInGameId());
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
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino1);
        player1.GetHand().AddDominoToHand(domino2);//player1 is suppose to start in game 1

        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);

        player3.GetHand().AddDominoToHand(domino1);
        player3.GetHand().AddDominoToHand(domino1);
        player3.GetHand().AddDominoToHand(domino1);
        player2.GetHand().AddDominoToHand(domino1);
        player3.GetHand().AddDominoToHand(domino1);
        player3.GetHand().AddDominoToHand(domino1);
        player3.GetHand().AddDominoToHand(domino3);//player3 is suppose to start in game 2

        int firstPlayerGame1 = game1.FirstPlayerToPlay();
        int firstPlayerGame2 = game2.FirstPlayerToPlay();
        Assert.Equal(player1.GetInGameId(), game1.GetListOfPlayer()[firstPlayerGame1].GetInGameId());
        Assert.Equal(player3.GetInGameId(), game2.GetListOfPlayer()[firstPlayerGame2].GetInGameId());
    }


}

