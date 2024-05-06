using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Chat
{
    public long MessageId { get; set; }

    public long GameId { get; set; }

    public long UserId { get; set; }

    public string MessageText { get; set; } = null!;

    public DateTime MessageTime { get; set; }

    public string MessageType { get; set; } = null!;

    public long? RecipientId { get; set; }

    public virtual UserEntity? Recipient { get; set; }

    public virtual UserEntity User { get; set; } = null!;
}
