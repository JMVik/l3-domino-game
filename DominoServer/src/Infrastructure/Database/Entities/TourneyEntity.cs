using DominoCommon.com.domino.common.Scripts;

using Infrastructure.Database.Entities.JoinEntities;

namespace Infrastructure.Database.Entities;

public class TourneyEntity
    {
        public int TourneyId { get; set; }
        public required string TourneyName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? OtherDetails { get; set; }
    }