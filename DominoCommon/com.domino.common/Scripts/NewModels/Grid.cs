using System;
using System.Collections.Generic;

namespace NewModels
{
    public class Grid
    {
        public List<List<int?>> grid; // Null indicates an empty spot
        public int Row { get; }
        public int Col { get; }

        public Grid(int nRow, int nCol)
        {
            grid = new List<List<int?>>();
            for (int i = 0; i < nRow; i++) // Define the grid size
            {
                grid.Add(new List<int?>());
                for (int j = 0; j < nCol; j++)
                {
                    grid[i].Add(null);
                }
            }
            Row = nRow;
            Col = nCol;
        }

        public void DisplayGrid() // Temp: print in the console
        {
            Console.WriteLine("Current State of the Grid:");
            for (int i = 0; i < grid.Count; i++)
            {
                for (int j = 0; j < grid[i].Count; j++)
                {
                    if (grid[i][j] != null)
                        Console.Write($"{grid[i][j]} |"); // Temp: print in the console
                    else
                        Console.Write("  |"); // Temp: print in the console
                }
                Console.WriteLine();
            }
        }
    }
}
