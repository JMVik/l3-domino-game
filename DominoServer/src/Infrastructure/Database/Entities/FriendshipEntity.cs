using System.ComponentModel.DataAnnotations.Schema;

namespace Infrastructure.Database.Entities;

public class FriendshipEntity
{
    public long UserId { get; set; }

    public long FriendId { get; set; }

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime DateStart { get; set; }

    public virtual UserEntity Friend { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
