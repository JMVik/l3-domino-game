namespace DominoCommon.com.domino.common.Scripts.Domain
{
    public class LobbyPlayer
    {
        public int ClientId { get; }
        public string Login { get; }
        public bool IsReady { get; set; } = false;

        public LobbyPlayer(int cliendId, string login)
        {
            ClientId = cliendId;
            Login = login;
        }

        public override bool Equals(object obj)
        {
            return obj is LobbyPlayer lb && lb.ClientId == ClientId;
        }

        public override int GetHashCode()
        {
            return ClientId ^ Login.GetHashCode();
        }
    }
}
