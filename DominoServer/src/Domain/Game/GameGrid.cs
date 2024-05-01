namespace Domain.Game;

public class GameGrid
{
    public const int EmptySpotValue = -1;
    public int Row { get; }
    public int Col { get; }
    public List<List<int>> Grid { get; }= []; 

    public GameGrid(int nRow, int nCol)
    {
        for (int i = 0; i < nRow; i++) // Define the grid size
        {
            Grid.Add([]);
            for (int j = 0; j < nCol; j++)
            {
                Grid[i].Add(EmptySpotValue);
            }
        }
        Row = nRow;
        Col = nCol;
    }
}
