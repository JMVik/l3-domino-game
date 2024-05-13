namespace Infrastructure.Database.Entities;

public class BanEntity
{
    public long BanId { get; set; }

    public DateOnly? StartBan { get; set; }

    public DateOnly? EndBan { get; set; }

    public long UserId { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
