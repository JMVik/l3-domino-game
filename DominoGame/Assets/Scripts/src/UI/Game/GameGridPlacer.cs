using System;
using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

using UnityEngine;

public class GameGridPlacer : MonoBehaviour
{
    [SerializeField] private float gap = 5f;
    [SerializeField] private GameObject gridContainer;
    [SerializeField] private DominoBoard dominoPrefab;

    private readonly List<DominoBoard> dominoes = new();
    private bool firstDominoPlaced;
    private float dominoWidth, dominoHeight;
    private float halfWidth, halfHeight, halfWidthAndHeight;

    private void Awake()
    {
        dominoWidth = dominoPrefab.GetComponent<RectTransform>().rect.width;
        dominoHeight = dominoPrefab.GetComponent<RectTransform>().rect.height;
        halfHeight = dominoHeight / 2;
        halfWidth = dominoWidth / 2;
        halfWidthAndHeight = halfWidth + halfHeight;
    }

    public void PlaceDomino(MoveDto move, GameGridDto gridIndex, GameGridDto gridValue)
    {
        if (!firstDominoPlaced)
        {
            PlaceFirstDomino(move, gridIndex, gridValue);
            firstDominoPlaced = true;
            return;
        }

        NearestDomino nearestDomino = GetNearestDomino(move, gridIndex);
        Vector3 position = GetPositionOfNewDomino(move, nearestDomino);
        DominoBoard newDomino = CreateDominoAndPlaceIt(move, position, nearestDomino, gridValue);
        UpdateGrids(move, dominoes.Count, gridIndex, gridValue);
        dominoes.Add(newDomino);
    }

    private DominoBoard CreateDominoAndPlaceIt(MoveDto move, Vector3 position, NearestDomino nearestDomino, GameGridDto gridValue)
    {
        DominoBoard newDomino = Instantiate(dominoPrefab, gridContainer.transform);
        RectTransform newDominoRect = newDomino.GetComponent<RectTransform>();
        newDominoRect.localPosition = position;

        switch (move.Orientation)
        {
            case Orientation.HorizontalRight:
            case Orientation.HorizontalLeft:
                newDomino.Alignement = DominoAlignement.Horizontal;
                newDominoRect.Rotate(new Vector3(0, 0, 90));
                if (HasToBeRotatedBy180Degree(move, nearestDomino, gridValue)) newDominoRect.Rotate(new Vector3(0, 0, 180));
                break;

            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
                newDomino.Alignement = DominoAlignement.Horizontal;
                newDominoRect.Rotate(new Vector3(0, 0, 90));
                break;

            case Orientation.VerticalDown:
            case Orientation.VerticalUp:
                newDomino.Alignement = DominoAlignement.Vertical;
                if (HasToBeRotatedBy180Degree(move, nearestDomino, gridValue)) newDominoRect.Rotate(new Vector3(0, 0, 180));
                break;

            case Orientation.PerpendicularVerticalFromRight:
            case Orientation.PerpendicularVerticalFromLeft:
                newDomino.Alignement = DominoAlignement.Vertical;
                break;
        }

        newDomino.SetUp(move.Domino);
        return newDomino;
    }

    private bool HasToBeRotatedBy180Degree(MoveDto move, NearestDomino nearestDomino, GameGridDto gridValue)
    {
        switch (move.Orientation)
        {
            case Orientation.VerticalDown:
            case Orientation.HorizontalRight:
                return move.Domino.Side1 != gridValue[nearestDomino.Row][nearestDomino.Col];
            case Orientation.VerticalUp:
            case Orientation.HorizontalLeft:
                return move.Domino.Side2 != gridValue[nearestDomino.Row][nearestDomino.Col];
        }

        throw new ArgumentOutOfRangeException();
    }

    private Vector3 GetPositionOfNewDomino(MoveDto move, NearestDomino nearestDomino)
    {
        float x = nearestDomino.Domino.GetComponent<RectTransform>().localPosition.x;
        float y = nearestDomino.Domino.GetComponent<RectTransform>().localPosition.y;

        switch (move.Orientation)
        {
            case Orientation.HorizontalRight:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += nearestDomino.Domino.Alignement == DominoAlignement.Vertical ? halfWidthAndHeight + gap : dominoHeight + gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    x += halfWidth;
                    y += halfWidthAndHeight + gap;
                }
                else // DominoRelativePosition.Bottom
                {
                    x += halfWidth;
                    y -= halfWidthAndHeight + gap;
                }
                break;

            case Orientation.HorizontalLeft:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Left)
                {
                    x -= nearestDomino.Domino.Alignement == DominoAlignement.Vertical ? halfWidthAndHeight + gap : dominoHeight + gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    x -= halfWidth;
                    y -= halfWidthAndHeight + gap;
                }
                else // DominoRelativePosition.Bottom
                {
                    x -= halfWidth;
                    y += halfWidthAndHeight + gap;
                }
                break;

            case Orientation.VerticalUp:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    y -= nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + gap : dominoHeight + gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += halfWidthAndHeight + gap;
                    y += halfWidth;
                }
                else // DominoRelativePosition.Left
                {
                    x -= halfWidthAndHeight + gap;
                    y += halfWidth;
                }
                break;

            case Orientation.VerticalDown:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Bottom)
                {
                    y += nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + gap : dominoHeight + gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += halfWidthAndHeight + gap;
                    y -= halfWidth;
                }
                else // DominoRelativePosition.Left
                {
                    x -= halfWidthAndHeight + gap;
                    y -= halfWidth;
                }
                break;

            case Orientation.PerpendicularVerticalFromRight:
                x -= halfWidthAndHeight + gap;
                break;

            case Orientation.PerpendicularVerticalFromLeft:
                x += halfWidthAndHeight + gap;
                break;

            case Orientation.PerpendicularHorizontalFromTop:
                y -= halfWidthAndHeight + gap;
                break;

            case Orientation.PerpendicularHorizontalFromBottom:
                y += halfWidthAndHeight + gap;
                break;
        }

        return new Vector3(x, y);
    }

    private NearestDomino GetNearestDomino(MoveDto move, GameGridDto gridIndex)
    {
        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                if (gridIndex[move.Row][move.Col + 1] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row][move.Col + 1]], DominoRelativePosition.Left, move.Row, move.Col + 1);
                if (gridIndex[move.Row + 1][move.Col] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row + 1][move.Col]], DominoRelativePosition.Top, move.Row + 1, move.Col);
                return new NearestDomino(dominoes[gridIndex[move.Row - 1][move.Col]], DominoRelativePosition.Bottom, move.Row - 1, move.Col);

            case Orientation.HorizontalRight:
                if (gridIndex[move.Row][move.Col - 1] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row][move.Col - 1]], DominoRelativePosition.Right, move.Row, move.Col - 1);
                if (gridIndex[move.Row + 1][move.Col] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row + 1][move.Col]], DominoRelativePosition.Top, move.Row + 1, move.Col);
                return new NearestDomino(dominoes[gridIndex[move.Row - 1][move.Col]], DominoRelativePosition.Bottom, move.Row - 1, move.Col);

            case Orientation.VerticalUp:
                if (gridIndex[move.Row][move.Col + 1] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row][move.Col + 1]], DominoRelativePosition.Left, move.Row, move.Col + 1);
                if (gridIndex[move.Row + 1][move.Col] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row + 1][move.Col]], DominoRelativePosition.Top, move.Row + 1, move.Col);
                return new NearestDomino(dominoes[gridIndex[move.Row][move.Col - 1]], DominoRelativePosition.Right, move.Row, move.Col - 1);

            case Orientation.VerticalDown:
               if (gridIndex[move.Row][move.Col + 1] != GameGridDto.EmptySpotValue)
                    return new NearestDomino(dominoes[gridIndex[move.Row][move.Col + 1]], DominoRelativePosition.Left, move.Row, move.Col + 1);
               if (gridIndex[move.Row - 1][move.Col] != GameGridDto.EmptySpotValue)
                   return new NearestDomino(dominoes[gridIndex[move.Row - 1][move.Col]], DominoRelativePosition.Bottom, move.Row - 1, move.Col);
               return new NearestDomino(dominoes[gridIndex[move.Row][move.Col - 1]], DominoRelativePosition.Right, move.Row, move.Col - 1);

            case Orientation.PerpendicularHorizontalFromTop:
                return new NearestDomino(dominoes[gridIndex[move.Row - 1][move.Col]], DominoRelativePosition.Bottom);

            case Orientation.PerpendicularHorizontalFromBottom:
                return new NearestDomino(dominoes[gridIndex[move.Row + 1][move.Col]], DominoRelativePosition.Top);

            case Orientation.PerpendicularVerticalFromLeft:
                return new NearestDomino(dominoes[gridIndex[move.Row][move.Col - 1]], DominoRelativePosition.Right);

            case Orientation.PerpendicularVerticalFromRight:
                return new NearestDomino(dominoes[gridIndex[move.Row][move.Col + 1]], DominoRelativePosition.Left);

            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private void PlaceFirstDomino(MoveDto move, GameGridDto gridIndex, GameGridDto gridValue)
    {
        DominoBoard domino = Instantiate(dominoPrefab, gridContainer.transform);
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
}


public class NearestDomino
{
    public int Col { get; set; }
    public int Row { get; set; }
    public DominoBoard Domino { get; set; }
    public DominoRelativePosition RelativePosition { get; set; }

    public NearestDomino(DominoBoard domino, DominoRelativePosition relativePosition)
    {
        Domino = domino;
        RelativePosition = relativePosition;
    }

    public NearestDomino(DominoBoard domino, DominoRelativePosition relativePosition, int row, int col) : this(domino, relativePosition)
    {
        Row = row;
        Col = col;
    }
}