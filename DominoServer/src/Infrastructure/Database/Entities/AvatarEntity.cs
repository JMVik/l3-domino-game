namespace Infrastructure.Database.Entities;

public class AvatarEntity
{
    public long AvatarId { get; set; }

    public byte[] Image { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
