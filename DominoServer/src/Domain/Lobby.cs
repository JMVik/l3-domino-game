namespace Domain;

public class Lobby(int id, LobbyPlayer creator, int maxNumberOfPlayer)
{
    public int Id { get; } = id;
    public LobbyPlayer Creator { get; } = creator;
    public int MaxNumberOfPlayer { get; } = maxNumberOfPlayer;
    public List<LobbyPlayer> PlayersInLobby { get; set; } = [];
    public Timer Timer { get; set; } = new();

    public bool IsEmpty()
    {
        return PlayersInLobby.Count == 0;
    }

    public bool IsFull()
    {
        return PlayersInLobby.Count == MaxNumberOfPlayer;
    }
}
