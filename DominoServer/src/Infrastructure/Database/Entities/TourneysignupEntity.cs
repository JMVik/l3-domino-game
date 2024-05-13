namespace Infrastructure.Database.Entities;

public class TourneysignupEntity
{
    public long TourneyId { get; set; }

    public long UserId { get; set; }

    public virtual TourneyEntity Tourney { get; set; } = null!;

    public virtual UserEntity User { get; set; } = null!;
}
