namespace Infrastructure.Database.Entities;

public class TourneyEntity
{
    public long TourneyId { get; set; }

    public string TourneyName { get; set; } = null!;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public string? OtherDetails { get; set; }
}
