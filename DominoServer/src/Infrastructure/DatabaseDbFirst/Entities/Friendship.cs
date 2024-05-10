using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Friendship
{
    public long UserId { get; set; }

    public long FriendId { get; set; }

    public DateTime DateStart { get; set; }

    public DateTime? DateEnd { get; set; }

    public bool? IsActive { get; set; }

    public virtual UserEntity Friend { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
