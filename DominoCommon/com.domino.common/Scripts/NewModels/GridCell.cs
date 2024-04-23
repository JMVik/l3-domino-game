using System.Data;

namespace NewModels
{
    public class GridCell
    {
        public int row { get; set; }
        public int col { get; set; }

        public override string ToString()
        {
            return $"[{row},{col}]";
        }
    }
}
