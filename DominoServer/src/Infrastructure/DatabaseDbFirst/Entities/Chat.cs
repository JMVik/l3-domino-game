using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Chat
{
    public int MessageId { get; set; }

    public int GameId { get; set; }

    public int UserId { get; set; }

    public string MessageText { get; set; } = null!;

    public DateTime MessageTime { get; set; }

    public string MessageType { get; set; } = null!;

    public int? RecipientId { get; set; }

    public virtual UserEntity? Recipient { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
