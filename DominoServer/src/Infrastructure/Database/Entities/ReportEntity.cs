namespace Infrastructure.Database.Entities;

public class ReportEntity
{
    public long RepId { get; set; }

    public long CombinantId { get; set; }

    public long OffenderId { get; set; }

    public DateTime DateReport { get; set; }

    public string Reason { get; set; } = null!;
}
