using System;
using System.Collections.Generic;

namespace NewModels
{
    public class MoveRecorder
    {
        public List<Move> moveHistory = new List<Move>();

        public void AddToHistory(Move move)
        {
            moveHistory.Add(move);
        }
    }
}
