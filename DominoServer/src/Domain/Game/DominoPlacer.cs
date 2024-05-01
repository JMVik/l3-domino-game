namespace Domain.Game;

public class DominoPlacer(GameGrid grid)
{
    public List<GridCell> EndPositions = [];
    public MoveRecorder MoveHistory = new();

    public void PlaceFirstDomino(GamePlayer currentPlayer, GameMove move)
    {
        AddFirstDomino(move);
        currentPlayer.Hand.Remove(move.Domino);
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
