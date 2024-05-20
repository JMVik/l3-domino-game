namespace Domain;

public class User(string email, string login)
{
    public long Id { get; set; }
    public string Email { get; } = email;
    public string Login { get; set; } = login;
    public int Score { get; set; }
    public DateTime DateSignup { get; set; }
    public DateTime Birthdate { get; set; }
    public string? Nationality { get; set; }
    public int NumberOfGamePlayed { get; set; }
    public int NumberOfGameWon { get; set; }
    public int NumberOfGameLost { get; set; }

    public User(User user) : this(user.Email, user.Login)
    {
        Id = user.Id;
        Score = user.Score;
        DateSignup = user.DateSignup;
        Birthdate = user.Birthdate;
        Nationality = user.Nationality;
        NumberOfGamePlayed = user.NumberOfGamePlayed;
        NumberOfGameWon = user.NumberOfGameWon;
        NumberOfGameLost = user.NumberOfGameLost;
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
