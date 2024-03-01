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
    Game game1=new Game();
    Game game2 = new Game();

    [Fact]
    public void IdGame_Test()
    {
        Assert.Equal(0, game1.GetId());
        Assert.Equal(1, game2.GetId());
    }
}

