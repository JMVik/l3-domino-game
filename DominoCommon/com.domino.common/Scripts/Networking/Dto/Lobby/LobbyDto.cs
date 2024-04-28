namespace DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby
{
    public class LobbyDto
    {
        public int Id { get; set; }
        public string Creator { get; set; } // Can be null
        public int MaxNumberOfPlayer { get; set; }
        public int NumberOfPlayer { get; set; }
    }
}
