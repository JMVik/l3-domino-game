namespace NewModels
{
    public class Move
    {
        public NDomino Domino { get; }
        public int Row { get; }
        public int Col { get; }
        public Orientation Orientation { get; }

        public Move(NDomino domino, int row, int col, Orientation orientation)
        {
            Domino = domino;
            Row = row;
            Col = col;
            Orientation = orientation;
        }

        public override string ToString() // Temp: print in the console
        {
            return $"Place {Domino.Side1}-{Domino.Side2} at ({Row}, {Col}) {Orientation}";
        }
    }
}
