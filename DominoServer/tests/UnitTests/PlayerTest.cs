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
    [Fact]
    public void Age_LessThan0Test()
    {
        Assert.Throws<InvalidAgeException>(()=> new Player(0, "elias", Player.Avatar.Avatar1, -2));
    }

    [Fact]
    public void Age_EqualTo0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player(0, "elias", Player.Avatar.Avatar1, 0));
    }

    [Fact]
    public void Age_GreaterThan0Test()
    {
        // Catch any exception possible
        var exception = Record.Exception(() => new Player(0, "elias", Player.Avatar.Avatar1, 1));

        // Check if no exception was raised
        Assert.Null(exception);
    }

}
