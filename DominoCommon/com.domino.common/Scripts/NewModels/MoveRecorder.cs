using System;
using System.Collections.Generic;

namespace NewModels
{
    public class MoveRecorder
    {
        public List<Move> moveHistory = new List<Move>();

        public void DisplayMoveHistory() // Temp: print in the console
        {
            Console.WriteLine("Historique des placements de domino");
            foreach (Move move in moveHistory)
                Console.WriteLine(move.ToString());
        }

        public void AddToHistory(Move move)
        {
            moveHistory.Add(move);
        }
    }
}
