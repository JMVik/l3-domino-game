using System;
using System.Collections.Generic;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class Tourney
{
    public long TourneyId { get; set; }

    public string TourneyName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? OtherDetails { get; set; }
}
