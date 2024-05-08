using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

using UnityEngine;

public class GameGrid : MonoBehaviour
{
    private GameGridPlacer placer;
    private readonly GameGridDto gridIndex = new(60, 60);
    private readonly GameGridDto gridValue = new(60, 60);

    private void Start()
    {
        placer = GetComponent<GameGridPlacer>();
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 6, Side2 = 6 }, Row = 60 / 2, Col = 60 / 2, Orientation = Orientation.PerpendicularVerticalFromLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 6 }, Row = 30, Col = 29, Orientation = Orientation.HorizontalLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 6 }, Row = 30, Col = 31, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 0 }, Row = 30, Col = 27, Orientation = Orientation.PerpendicularVerticalFromRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 2 }, Row = 30, Col = 33, Orientation = Orientation.VerticalUp });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 3 }, Row = 28, Col = 33, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 3 }, Row = 28, Col = 35, Orientation = Orientation.VerticalDown });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 2 }, Row = 30, Col = 35, Orientation = Orientation.PerpendicularHorizontalFromTop });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 1 }, Row = 30, Col = 26, Orientation = Orientation.HorizontalLeft });
    }

    public void PlaceDomino(MoveDto move)
    {
        placer.PlaceDomino(move, gridIndex, gridValue);
    }
}
