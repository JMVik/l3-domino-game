namespace Domain.Game;

public class Game(int id, List<GamePlayer> players)
{
    private const int NumberOfDominoesPerPlayer = 7;

    public int Id { get; } = id;
    public List<GamePlayer> Players { get; } = players;
    public GamePlayer PlayerPlaying  => Players[currentPlayerIndex];
    public Timer StartTimer { get; set; } = new();
    public DominoStack Stack { get; } = new();

    private int currentPlayerIndex;

    public void DistributeDominoes()
    {
        foreach (GamePlayer player in Players)
        {
            for (int i = 0; i < NumberOfDominoesPerPlayer; i++)
            {
                Domino? domino = Stack.Draw();
                if (domino is null) break;
                player.Hand.Add(domino);
            }
        }
    }

    public void NextTurn()
    {
        currentPlayerIndex = (currentPlayerIndex + 1) % Players.Count;
    }
}