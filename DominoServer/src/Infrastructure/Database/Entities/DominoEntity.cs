using Domain.Game;

namespace Infrastructure.Database.Entities;

public class DominoEntity
{
    public long DomId { get; set; }

    public int Side1 { get; set; }

    public int Side2 { get; set; }

    public Domino ToDomainEntity()
    {
        return new Domino(Side1, Side2);
    }
}
