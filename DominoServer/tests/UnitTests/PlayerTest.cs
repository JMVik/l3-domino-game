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
        Assert.Throws<InvalidAgeException>(() => new Player("elias", PlayerAvatar.Avatar1, -2));
    }

    /*[Fact]
    public void Age_EqualTo0Test()
    {
        Assert.Throws<InvalidAgeException>(() => new Player("elias", PlayerAvatar.PlayerAvatar1, 0));
    }*/

    [Fact]
    public void Age_GreaterThan0Test()
    {

        var exception = Record.Exception(() => new Player("elias", PlayerAvatar.Avatar1, 1));


        Assert.Null(exception);
    }

    [Fact]
    public void InvalidLogin_Test()
    {
        Assert.Throws<InvalidLoginException>(() => new Player("", PlayerAvatar.Avatar1, 22));
    }
}
