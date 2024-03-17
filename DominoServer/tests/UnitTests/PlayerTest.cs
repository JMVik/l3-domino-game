using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Enums;

namespace UnitTests;
public class PlayerTest
{
    [Fact]
    public void Age_LessThan0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player("elias", Avatar.Avatar1, -2));
    }

    /*[Fact]
    public void Age_EqualTo0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player("elias", Avatar.Avatar1, 0));
    }*/

    [Fact]
    public void Age_GreaterThan0Test()
    {

        var exception = Record.Exception(() => new Player("elias", Avatar.Avatar1, 1));


        Assert.Null(exception);
    }


    //TODO check if needed
    /*[Fact]
    public void IdPlayer_Test()
    {
        Assert.Equal(0, player1.GetId());
        Assert.Equal(1, player2.GetId());
    }*/

    [Fact]
    public void LoginUnicity_Test()
    {
        Player player1 = new Player("Robert", Avatar.Avatar1, 10);
        Assert.Throws<ArgumentException>(() => new Player("elias", Avatar.Avatar1, 10));
    }

}
