namespace Infrastructure.Database.Entities;

public class NationalityEntity
{
    public long NationalityId { get; set; }

    public string Name { get; set; }

    public virtual ICollection<UserEntity> Users { get; set; } = null!;
}
