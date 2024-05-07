namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class MovesDto
    {
        public DominoDto Domino { get; set; }
        public int Row { get; set; }
        public int Col { get; set; }
        public Orientation Orientation { get; set; }
        public long PlayerId { get; set; }
    }
}
