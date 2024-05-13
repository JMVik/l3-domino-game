namespace Infrastructure.Database.Entities;

public class LoginEntity
{
    public long UserId { get; set; }

    public DateTime DateLogin { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
