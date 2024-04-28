namespace Domain;

public class GamePlayer(User user) : User(user)
{
    public bool IsReady { get; set; } = false;
}
