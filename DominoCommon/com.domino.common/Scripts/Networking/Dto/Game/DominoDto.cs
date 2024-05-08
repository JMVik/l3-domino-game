namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class DominoDto
    {
        public int Side1 { get; set; }
        public int Side2 { get; set; }

        public bool IsDouble()
        {
            return Side1 == Side2;
        }
    }
}
