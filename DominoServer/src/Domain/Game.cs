namespace Domain;

public class Game
{
    public int Id { get; set; }
    public List<GamePlayer> Players { get; set; } = [];
}