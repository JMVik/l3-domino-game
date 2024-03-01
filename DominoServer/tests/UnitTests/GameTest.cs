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
    //TODO change that
    Game game1 = new Game(Game.GameMode.Ranked);
    Game game2 = new Game(Game.GameMode.Ranked);
    Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
    Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);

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
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRank(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankException>(() => game1.UpdateScore());
    }

    [Fact]
    public void scoreDistribution3Players_Test()
    {
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRank(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankException>(() => game1.UpdateScore());
    }

    [Fact]
    public void scoreDistribution4Players_Test()
    {
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRank(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidRankException>(() => game1.UpdateScore());
    }

    [Fact]
    public void AddPlayerToGame_Test()
    {
        //pas top pour les test unitaires 
        //peut etre tout mettre en publique
        player1.SetRank(-10);
        game1.AddPlayerToGame(player1);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        game1.AddPlayerToGame(player2);
        Assert.Throws<InvalidNumberOfPlayerException>(() => game1.AddPlayerToGame(player2));
    }
}

