using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

using Domain;

namespace Infrastructure.Database.Entities;

public class UserEntity
{
    public long UserId { get; set; }

    [RegularExpression("^[A-Za-z]+[A-Za-z0-9]*$", ErrorMessage = "Invalid login format.")]
    public string Login { get; set; } = null!;

    [StringLength(255, MinimumLength = 8)]
    [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one letter, one digit, and one special character.")]
    public string Password { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = null!;

    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime DateSignup { get; set; }

    public string? UserAvatar { get; set; }

    //[DataType(DataType.Date)]
    //[RegularExpression("^((19|20)\\d\\d)-(0?[1-9]|1[012])-(0?[1-9]|[12][0-9]|3[01])$", ErrorMessage = "Invalid date format. Date should be in YYYY-MM-DD format.")]
    //[CustomValidation(typeof(UserEntity), "ValidateBirthday")]
    //public DateOnly Birthday { get; set; }

    //public DateTime? DateDeletion { get; set; }

    public long? NationalityId { get; set; }

    public virtual ICollection<BanEntity> Bans { get; set; } = [];

    public virtual ICollection<ChatEntity> ChatRecipients { get; set; } = [];

    public virtual ICollection<ChatEntity> ChatUsers { get; set; } = [];

    public virtual ICollection<FriendshipEntity> FriendshipFriends { get; set; } = [];

    public virtual ICollection<FriendshipEntity> FriendshipUsers { get; set; } = [];

    public virtual NationalityEntity? Nationality { get; set; }

    public virtual ICollection<PlayerEntity> Players { get; set; } = [];

    public virtual ScoreEntity? Score { get; set; }

    public virtual ICollection<UserRoleEntity> UserRoles { get; set; } = [];

    public virtual ICollection<FriendRequestEntity> FriendRequestsAsked { get; set; } = [];
    public virtual ICollection<FriendRequestEntity> FriendRequestsApplicant { get; set; } = [];


    public static ValidationResult ValidateBirthday(DateTime birthday, ValidationContext context)
    {
        if (birthday <= DateTime.Now && birthday >= DateTime.Parse("1940-01-01"))
        {
            return ValidationResult.Success;
        }
        return new ValidationResult("Birthday must be between 1940-01-01 and the current date.");
    }

    public User ToDomainEntity()
    {
        return new User(Email, Login)
        {
            Id = UserId
        };
    }
}
