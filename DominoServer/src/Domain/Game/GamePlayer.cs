using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Networking;

namespace Domain.Game;

public class GamePlayer(User user) : User(user)
{
    public bool IsReady { get; set; } = false;
    public List<Domino> Hand { get; } = [];

    public void AddDominoToHand(Domino domino)
    {
        Hand.Add(domino);
    }
}
