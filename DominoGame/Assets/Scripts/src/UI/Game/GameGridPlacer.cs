using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

using UnityEngine;

public class GameGridPlacer : MonoBehaviour
{
    private GameGrid gameGrid;

    private bool firstDominoPlaced;

    public void PlaceDomino(MoveDto move, GameGridDto gridIndex, GameGridDto gridValue, List<DominoBoard> dominoes)
    {
        if (!firstDominoPlaced)
        {
            PlaceFirstDomino(move, gridIndex, gridValue, dominoes);
            firstDominoPlaced = true;
            return;
        }

        NearestDomino nearestDomino = NearestDomino.GetNearestDomino(move, gridIndex, dominoes);
        Vector3 position = gameGrid.GetPositionOfNewDomino(move, nearestDomino);
        DominoBoard newDomino = CreateDominoAndPlaceIt(move, position, nearestDomino, gridValue);
        UpdateGrids(move, dominoes.Count, gridIndex, gridValue);
        dominoes.Add(newDomino);
    }

    private DominoBoard CreateDominoAndPlaceIt(MoveDto move, Vector3 position, NearestDomino nearestDomino, GameGridDto gridValue)
    {
        DominoBoard newDomino = Instantiate(gameGrid.DominoPrefab, gameGrid.GridContainer.transform);
        RectTransform newDominoRect = newDomino.GetComponent<RectTransform>();
        newDominoRect.localPosition = position;

        switch (move.Orientation)
        {
            case Orientation.HorizontalRight:
            case Orientation.HorizontalLeft:
                newDomino.Alignement = DominoAlignement.Horizontal;
                newDominoRect.Rotate(new Vector3(0, 0, 90));
                if (HasToBeRotatedBy180Degree(move, nearestDomino, gridValue))
                {
                    newDominoRect.Rotate(new Vector3(0, 0, 180));
                }
                break;

            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
                newDomino.Alignement = DominoAlignement.Horizontal;
                newDominoRect.Rotate(new Vector3(0, 0, 90));
                break;

            case Orientation.VerticalDown:
            case Orientation.VerticalUp:
                newDomino.Alignement = DominoAlignement.Vertical;
                if (HasToBeRotatedBy180Degree(move, nearestDomino, gridValue))
                {
                    newDominoRect.Rotate(new Vector3(0, 0, 180));
                }
                break;

            case Orientation.PerpendicularVerticalFromRight:
            case Orientation.PerpendicularVerticalFromLeft:
                newDomino.Alignement = DominoAlignement.Vertical;
                break;
        }

        newDomino.SetUp(move.Domino);
        return newDomino;
    }

    private static bool HasToBeRotatedBy180Degree(MoveDto move, NearestDomino nearestDomino, GameGridDto gridValue)
    {
        switch (move.Orientation)
        {
            case Orientation.VerticalDown:
            case Orientation.HorizontalRight:
                return move.Domino.Side1 != gridValue[nearestDomino.Row][nearestDomino.Col];
            case Orientation.VerticalUp:
            case Orientation.HorizontalLeft:
                return move.Domino.Side2 != gridValue[nearestDomino.Row][nearestDomino.Col];
            default:
                return false;
        }
    }

    private void PlaceFirstDomino(MoveDto move, GameGridDto gridIndex, GameGridDto gridValue, List<DominoBoard> dominoes)
    {
        DominoBoard domino = Instantiate(gameGrid.DominoPrefab, gameGrid.GridContainer.transform);
        domino.SetUp(move.Domino);
        RectTransform dominoRectTransform = domino.GetComponent<RectTransform>();
        dominoRectTransform.localPosition = new Vector3(0, 0);

        switch (move.Orientation)
        {
            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
            case Orientation.HorizontalRight:
            case Orientation.HorizontalLeft:
                domino.Alignement = DominoAlignement.Horizontal;
                dominoRectTransform.Rotate(new Vector3(0, 0, 90));
                break;
            case Orientation.PerpendicularVerticalFromLeft:
            case Orientation.PerpendicularVerticalFromRight:
            case Orientation.VerticalUp:
            case Orientation.VerticalDown:
                domino.Alignement = DominoAlignement.Vertical;
                break;
        }

        UpdateGrids(move, dominoes.Count, gridIndex, gridValue);
        dominoes.Add(domino);
    }

    private static void UpdateGrids(MoveDto move, int index, GameGridDto gridIndex, GameGridDto gridValue)
    {
        bool normalOrientation;
        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                normalOrientation = gridValue[move.Row][move.Col + 1] == move.Domino.Side1 ||
                                    gridValue[move.Row - 1][move.Col] == move.Domino.Side1 ||
                                    gridValue[move.Row + 1][move.Col] == move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridIndex[move.Row][move.Col - 1] = index; gridValue[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.HorizontalRight:
                normalOrientation = gridValue[move.Row][move.Col - 1] == move.Domino.Side1 ||
                                    gridValue[move.Row - 1][move.Col] == move.Domino.Side1 ||
                                    gridValue[move.Row + 1][move.Col] == move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridIndex[move.Row][move.Col + 1] = index; gridValue[move.Row][move.Col + 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalUp:
                normalOrientation = gridValue[move.Row + 1][move.Col] == move.Domino.Side1 ||
                                    gridValue[move.Row][move.Col - 1] == move.Domino.Side1 ||
                                    gridValue[move.Row][move.Col + 1] == move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridIndex[move.Row - 1][move.Col] = index; gridValue[move.Row - 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalDown:
                normalOrientation = gridValue[move.Row - 1][move.Col] == move.Domino.Side1 ||
                                    gridValue[move.Row][move.Col - 1] == move.Domino.Side1 || 
                                    gridValue[move.Row][move.Col + 1] == move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridIndex[move.Row + 1][move.Col] = index; gridValue[move.Row + 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
                gridIndex[move.Row][move.Col - 1] = index; gridValue[move.Row][move.Col - 1] = move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = move.Domino.Side1;
                gridIndex[move.Row][move.Col + 1] = index; gridValue[move.Row][move.Col + 1] = move.Domino.Side1;
                break;
            case Orientation.PerpendicularVerticalFromLeft:
            case Orientation.PerpendicularVerticalFromRight:
                gridIndex[move.Row - 1][move.Col] = index; gridValue[move.Row - 1][move.Col] = move.Domino.Side1;
                gridIndex[move.Row][move.Col] = index; gridValue[move.Row][move.Col] = move.Domino.Side1;
                gridIndex[move.Row + 1][move.Col] = index; gridValue[move.Row + 1][move.Col] = move.Domino.Side1;
                break;
        }
    }

    public void SetGameGrid(GameGrid newGameGrid)
    {
        gameGrid = newGameGrid;
    }
}