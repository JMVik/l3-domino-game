using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Login
{
    public long UserId { get; set; }

    public DateTime DateLogin { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
