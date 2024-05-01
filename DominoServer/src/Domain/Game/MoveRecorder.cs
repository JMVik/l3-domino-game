namespace Domain.Game;

public class MoveRecorder
{
    private readonly List<GameMove> moveHistory = [];

    public void AddToHistory(GameMove move)
    {
        moveHistory.Add(move);
    }

    public GameMove LastMove()
    {
        return moveHistory.Last();
    }
}
