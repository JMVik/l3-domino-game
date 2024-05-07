using DominoCommon.com.domino.common.Scripts.Networking;

namespace Domain.Game;

public class DominoPlacer(GameGrid grid)
{
    public List<GridCell> EndPositions = [];
    public MoveRecorder MoveHistory = new();
    private readonly MoveValidator validator = new(grid);

    public void PlaceFirstDomino(GamePlayer currentPlayer, GameMove move)
    {
        AddFirstDomino(move);
        currentPlayer.Hand.RemoveAll(d => d == move.Domino);
    }

    private void AddFirstDomino(GameMove move)
    {
        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                bool normalOrientation = grid.Grid[move.Row][move.Col + 1] == move.Domino.Side1 ||
                    grid.Grid[move.Row - 1][move.Col] == move.Domino.Side1 ||
                    grid.Grid[move.Row + 1][move.Col] == move.Domino.Side1;
                grid.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                grid.Grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                EndPositions.Add(new GridCell(move.Row, move.Col));
                break;
            case Orientation.PerpendicularVerticalFromLeft:
                grid.Grid[move.Row - 1][move.Col] = move.Domino.Side1;
                grid.Grid[move.Row][move.Col] = move.Domino.Side1;
                grid.Grid[move.Row + 1][move.Col] = move.Domino.Side1;
                EndPositions.Add(new GridCell(move.Row, move.Col));
                break;
        }
        MoveHistory.AddToHistory(move);
        UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
    }

    private bool CanPlaceDomino(GameMove move)
    {
        if (move.Row < 0 || move.Col < 0 || move.Row > grid.Row - 1 || move.Col > grid.Col - 1) return false;

        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                return validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: false);
            case Orientation.HorizontalRight:
                return validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: true);
            case Orientation.VerticalUp:
                return validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: false);
            case Orientation.VerticalDown:
                return validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: true);
            case Orientation.PerpendicularHorizontalFromBottom:
                return validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: false);
            case Orientation.PerpendicularHorizontalFromTop:
                return validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: true);
            case Orientation.PerpendicularVerticalFromLeft:
                return validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: true);
            case Orientation.PerpendicularVerticalFromRight:
                return validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: false);
            default:
                return false;
        }
    }

    public List<GameMove> GetDominoPossibleMoves(Domino domino, long playerId)
    {
        List<GameMove> possibleMoves = [];

        foreach (var endPos in EndPositions)
        {
            if (domino.Side1 == domino.Side2)
            {
                Orientation[] perpendicularOrientations = { Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight };
                foreach (Orientation orientation in perpendicularOrientations)
                    if (CanPlaceDomino(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId)))
                    {
                        possibleMoves.Add(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId));
                    }
                continue;
            }
            Orientation[] normalOrientations = { Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp };
            foreach (Orientation orientation in normalOrientations)
                if (CanPlaceDomino(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId)))
                    possibleMoves.Add(new GameMove(domino, endPos.Row, endPos.Col, orientation, playerId));
        }
        return possibleMoves;
    }

    public List<GameMove> GetPlayerPossibleMoves(GamePlayer player)
    {
        List<GameMove> possibleMoves = [];

        foreach (Domino domino in player.Hand)
            foreach (GameMove possibleMove in GetDominoPossibleMoves(domino, player.Id))
                possibleMoves.Add(possibleMove);
        return possibleMoves;
    }

    private void AddDomino(GameMove move)
    {
        bool normalOrientation;

        switch (move.Orientation)
        {
            case Orientation.HorizontalLeft:
                normalOrientation = (grid.Grid[move.Row][move.Col + 1] == move.Domino.Side1) || (grid.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.Grid[move.Row + 1][move.Col] == move.Domino.Side1);
                grid.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                grid.Grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.HorizontalRight:
                normalOrientation = (grid.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.Grid[move.Row + 1][move.Col] == move.Domino.Side1);
                grid.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                grid.Grid[move.Row][move.Col + 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalUp:
                normalOrientation = (grid.Grid[move.Row + 1][move.Col] == move.Domino.Side1) || (grid.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.Grid[move.Row][move.Col + 1] == move.Domino.Side1);
                grid.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                grid.Grid[move.Row - 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.VerticalDown:
                normalOrientation = (grid.Grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.Grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.Grid[move.Row][move.Col + 1] == move.Domino.Side1);
                grid.Grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                grid.Grid[move.Row + 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                break;
            case Orientation.PerpendicularHorizontalFromBottom:
            case Orientation.PerpendicularHorizontalFromTop:
                grid.Grid[move.Row][move.Col - 1] = move.Domino.Side1;
                grid.Grid[move.Row][move.Col] = move.Domino.Side1;
                grid.Grid[move.Row][move.Col + 1] = move.Domino.Side1;
                break;
            case Orientation.PerpendicularVerticalFromLeft:
            case Orientation.PerpendicularVerticalFromRight:
                grid.Grid[move.Row - 1][move.Col] = move.Domino.Side1;
                grid.Grid[move.Row][move.Col] = move.Domino.Side1;
                grid.Grid[move.Row + 1][move.Col] = move.Domino.Side1;
                break;
        }
        //moveHistory.AddToHistory(move);
        UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
        foreach (GridCell endPos in EndPositions)
            Console.WriteLine(endPos.ToString());
    }

    private void UpdatePlacementPositions(int row, int col, Orientation orientation)
    {
        List<GridCell> newEndPos = [];

        foreach (GridCell cell in EndPositions)
        {
            if (grid.Grid[cell.Row][cell.Col] == GameGrid.EmptySpotValue)
            {
                newEndPos.Add(cell);
            }
        }

        switch (orientation)
        {
            case Orientation.HorizontalLeft:
                if (col - 2 > 0)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.HorizontalRight:
                if (col + 2 < grid.Row - 1)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.VerticalUp:
                if (row - 2 > 0)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.VerticalDown:
                if (row + 2 < grid.Col - 1)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.PerpendicularHorizontalFromBottom:
                if (row - 1 > 0)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.PerpendicularHorizontalFromTop:
                if (row + 1 < grid.Row)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.PerpendicularVerticalFromLeft:
                if (col + 1 < grid.Col - 1)
                    newEndPos.Add(new GridCell(row, col));
                break;
            case Orientation.PerpendicularVerticalFromRight:
                if (col - 1 > 0)
                    newEndPos.Add(new GridCell(row, col));
                break;
        }

        EndPositions.Clear();
        EndPositions = newEndPos;
    }
}
