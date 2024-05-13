namespace Infrastructure.Database.Entities;

public class NationalityEntity
{
    public long NationalityId { get; set; }

    public string Country { get; set; } = null!;

    public virtual ICollection<UserEntity> Users { get; set; } = new List<UserEntity>();
}
