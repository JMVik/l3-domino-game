namespace Domain;

public class Lobby(int id, LobbyPlayer creator, int maxNumberOfPlayer, bool isPublic, string name, bool ranked, string code)
{
    public int Id { get; } = id;
    public LobbyPlayer Creator { get; set; } = creator;
    public int MaxNumberOfPlayer { get; } = maxNumberOfPlayer;
    public List<LobbyPlayer> PlayersInLobby { get; set; } = [];
    public Timer Timer { get; set; } = new();
    public bool IsPublic { get; set; } = isPublic;
    public string Name { get; set; } = name;
    public bool Ranked { get; set; } = ranked;
    public string Code { get; set; } = code;

    public bool IsEmpty()
    {
        return PlayersInLobby.Count == 0;
    }

    public bool IsFull()
    {
        return PlayersInLobby.Count == MaxNumberOfPlayer;
    }
}
