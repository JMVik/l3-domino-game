namespace DominoCommon.com.domino.common.Scripts
{
    public class LobbyPlayer
    {
        public long ClientId { get; set; }
        public string Login { get; set; }
        public bool IsReady { get; set; } = false;

        public override bool Equals(object obj)
        {
            return obj is LobbyPlayer lb && lb.ClientId == ClientId;
        }
    }
}
