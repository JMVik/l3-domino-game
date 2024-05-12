using DominoCommon.com.domino.common.Scripts.Networking;

namespace Domain.Game;

public class DominoPlacer(GameGridDto gridDto)
{
    public List<GridCell> EndPositions = [];
    public MoveRecorder MoveHistory = new();
    private readonly MoveValidator validator = new(gridDto);

    public void PlaceFirstDomino(GamePlayer currentPlayer, GameMove move)
    {
        AddFirstDomino(move);
        currentPlayer.Hand.Remove(move.Domino);
    }

    public bool PlaceDomino(GamePlayer currentPlayer, GameMove move)
    {
        if (CanPlaceDomino(move) && currentPlayer.Hand.Contains(move.Domino))
        {
            AddDomino(move);
            currentPlayer.Hand.Remove(move.Domino);
            return true;
        }
        return false;
    }

    private void AddFirstDomino(GameMove move)
    {
        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                bool normalOrientation = gridDto.Grid[move.Row][move.Col + 1] == move.Domino.Side1 ||
                    gridDto.Grid[move.Row - 1][move.Col] == move.Domino.Side1 ||
                    gridDto.Grid[move.Row + 1][move.Col] == move.Domino.Side1;
                gridDto.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridDto.Grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                EndPositions.Add(new GridCell(move.Row, move.Col + 1));
                break;
            case Orientation.PerpendicularVerticalFromLeft:
                gridDto.Grid[move.Row - 1][move.Col] = move.Domino.Side1;
                gridDto.Grid[move.Row][move.Col] = move.Domino.Side1;
                gridDto.Grid[move.Row + 1][move.Col] = move.Domino.Side1;
                EndPositions.Add(new GridCell(move.Row, move.Col - 1));
                break;
        }
        MoveHistory.AddToHistory(move);
        UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
    }

    private bool CanPlaceDomino(GameMove move)
    {
        if (!MovementOnAnEndPos(move)) return false;

        if (move.Row < 0 || move.Col < 0 || move.Row > gridDto.Row - 1 || move.Col > gridDto.Col - 1) return false;

        return move.Orientation switch
        {
            Orientation.HorizontalLeft => validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: false),
            Orientation.HorizontalRight => validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: true),
            Orientation.VerticalUp => validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: false),
            Orientation.VerticalDown => validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: true),
            Orientation.PerpendicularHorizontalFromBottom => validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: false),
            Orientation.PerpendicularHorizontalFromTop => validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: true),
            Orientation.PerpendicularVerticalFromLeft => validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: true),
            Orientation.PerpendicularVerticalFromRight => validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: false),
            _ => false
        };
    }

    public List<GameMove> GetDominoPossibleMoves(Domino domino, long playerId)
    {
        List<GameMove> possibleMoves = [];

        foreach (GridCell endPos in EndPositions)
        {
            if (domino.Side1 == domino.Side2)
            {
                Orientation[] perpendicularOrientations = [Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight];
                foreach (Orientation orientation in perpendicularOrientations)
                {
                    if (CanPlaceDomino(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId)))
                    {
                        possibleMoves.Add(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId));
                    }
                }
                continue;
            }

            Orientation[] normalOrientations = [Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp];
            foreach (Orientation orientation in normalOrientations)
            {
                if (CanPlaceDomino(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId)))
                {
                    possibleMoves.Add(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId));
                }
            }
        }
        return possibleMoves;
    }

    public List<GameMove> GetPlayerPossibleMoves(GamePlayer player)
    {
        List<GameMove> possibleMoves = [];

        foreach (Domino domino in player.Hand)
        {
            foreach (GameMove possibleMove in GetDominoPossibleMoves(domino, player.Id))
            {
                possibleMoves.Add(possibleMove);
            }
        }

        return possibleMoves;
    }

    private void AddDomino(GameMove move)
    {
        bool normalOrientation;

        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                normalOrientation = (gridDto.Grid[move.Row][move.Col + 1] == move.Domino.Side1) || (gridDto.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (gridDto.Grid[move.Row + 1][move.Col] == move.Domino.Side1);
                gridDto.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridDto.Grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.HorizontalRight:
                normalOrientation = (gridDto.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (gridDto.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (gridDto.Grid[move.Row + 1][move.Col] == move.Domino.Side1);
                gridDto.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridDto.Grid[move.Row][move.Col + 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalUp:
                normalOrientation = (gridDto.Grid[move.Row + 1][move.Col] == move.Domino.Side1) || (gridDto.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (gridDto.Grid[move.Row][move.Col + 1] == move.Domino.Side1);
                gridDto.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridDto.Grid[move.Row - 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalDown:
                normalOrientation = (gridDto.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (gridDto.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (gridDto.Grid[move.Row][move.Col + 1] == move.Domino.Side1);
                gridDto.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                gridDto.Grid[move.Row + 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
                gridDto.Grid[move.Row][move.Col - 1] = move.Domino.Side1;
                gridDto.Grid[move.Row][move.Col] = move.Domino.Side1;
                gridDto.Grid[move.Row][move.Col + 1] = move.Domino.Side1;
                break;
            case Orientation.PerpendicularVerticalFromLeft:
            case Orientation.PerpendicularVerticalFromRight:
                gridDto.Grid[move.Row - 1][move.Col] = move.Domino.Side1;
                gridDto.Grid[move.Row][move.Col] = move.Domino.Side1;
                gridDto.Grid[move.Row + 1][move.Col] = move.Domino.Side1;
                break;
        }
        MoveHistory.AddToHistory(move);
        UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
    }

    private void UpdatePlacementPositions(int row, int col, Orientation orientation)
    {
        List<GridCell> newEndPos = [];

        foreach (GridCell cell in EndPositions)
        {
            if (gridDto.Grid[cell.Row][cell.Col] == GameGridDto.EmptySpotValue)
            {
                newEndPos.Add(cell);
            }
        }

        switch (orientation)
        {
            case Orientation.HorizontalLeft:
                if (col - 2 > 0)
                    newEndPos.Add(new GridCell(row, col - 2));
                break;
            case Orientation.HorizontalRight:
                if (col + 2 < gridDto.Row - 1)
                    newEndPos.Add(new GridCell(row, col + 2));
                break;
            case Orientation.VerticalUp:
                if (row - 2 > 0)
                    newEndPos.Add(new GridCell(row - 2, col));
                break;
            case Orientation.VerticalDown:
                if (row + 2 < gridDto.Col - 1)
                    newEndPos.Add(new GridCell(row + 2, col));
                break;
            case Orientation.PerpendicularHorizontalFromBottom:
                if (row - 1 > 0)
                    newEndPos.Add(new GridCell(row - 1, col));
                break;
            case Orientation.PerpendicularHorizontalFromTop:
                if (row + 1 < gridDto.Row)
                    newEndPos.Add(new GridCell(row + 1, col));
                break;
            case Orientation.PerpendicularVerticalFromLeft:
                if (col + 1 < gridDto.Col - 1)
                    newEndPos.Add(new GridCell(row, col + 1));
                break;
            case Orientation.PerpendicularVerticalFromRight:
                if (col - 1 > 0)
                    newEndPos.Add(new GridCell(row, col - 1));
                break;
        }

        EndPositions.Clear();
        EndPositions = newEndPos;
    }

    private bool MovementOnAnEndPos(GameMove move)
    {
        foreach (var cell in EndPositions)
        {
            if (cell.Row == move.Row && cell.Col == move.Col)
            {
                return true;
            }
        }
        return false;
    }
}
