using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Ban
{
    public int BanId { get; set; }

    public DateOnly? StartBan { get; set; }

    public DateOnly? EndBan { get; set; }

    public int UserId { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
