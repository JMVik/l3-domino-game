namespace NewModels
{
    public class GridCell
    {
        public int Row { get; set; }
        public int Col { get; set; }

        public override string ToString()
        {
            return $"[{Row},{Col}]";
        }
    }
}
