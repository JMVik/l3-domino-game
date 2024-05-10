using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class UserRole
{
    public long UserId { get; set; }

    public long RoleId { get; set; }

    public DateTime RoleStart { get; set; }

    public DateTime? RoleEnd { get; set; }

    public bool? RoleIsActive { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
