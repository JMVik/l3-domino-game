using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using DominoCommon.com.domino.common.Scripts.Exceptions;
namespace UnitTests;
public class PlayerTest
{
    Player player1 = new Player("elias", Player.Avatar.Avatar1, 10);
    Player player2 = new Player("elias", Player.Avatar.Avatar1, 10);

    [Fact]
    public void Age_LessThan0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player("elias", Player.Avatar.Avatar1, -2));
    }

    [Fact]
    public void Age_EqualTo0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player("elias", Player.Avatar.Avatar1, 0));
    }

    //TODO check if needed
    [Fact]
    public void Age_GreaterThan0Test()
    {
        // Catch any exception possible
        var exception = Record.Exception(() => new Player("elias", Player.Avatar.Avatar1, 1));

        // Check if no exception was raised
        Assert.Null(exception);
    }

    //TODO check if needed
    /*[Fact]
    public void IdPlayer_Test()
    {
        Assert.Equal(0, player1.GetId());
        Assert.Equal(1, player2.GetId());
    }*/
}
