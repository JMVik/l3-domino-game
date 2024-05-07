namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Game
{
    public class PlayerPlayDto
    {
        public PlayActionType PlayActionType { get; set; }
        public long IdUserPlayed { get; set; }
        public MovesDto Moves { get; set; }
    }
}
