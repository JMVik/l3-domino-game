namespace Domain;

public class User(string email, string login)
{
    public long Id { get; set; }
    public string Email { get; } = email;
    public string Login { get; } = login;
    public int Score { get; set; } = 10000;

    public User(User user) : this(user.Email, user.Login)
    {
        Id = user.Id;
    }

    public override bool Equals(object? obj)
    {
        return obj is User user && Id == user.Id;
    }

    public override int GetHashCode()
    {
        return Email.GetHashCode() ^ Login.GetHashCode();
    }
}
