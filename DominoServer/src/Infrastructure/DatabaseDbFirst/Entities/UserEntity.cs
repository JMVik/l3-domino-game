using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Infrastructure.DatabaseDbFirst.Entities;

namespace Infrastructure.DatabaseDbFirst.Entities;

public partial class UserEntity
{
    public long UserId { get; set; }

    [RegularExpression("^[A-Za-z]+[A-Za-z0-9]*$", ErrorMessage = "Invalid login format.")]
    public string Login { get; set; } = null!;

    [StringLength(255, MinimumLength = 8)]
    [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one letter, one digit, and one special character.")]
    public string Password { get; set; } = null!;

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public string Email { get; set; } = null!;

    public DateTime DateSignup { get; set; }

    public string? UserAvatar { get; set; }

    [DataType(DataType.Date)]
    [RegularExpression("^((19|20)\\d\\d)-(0?[1-9]|1[012])-(0?[1-9]|[12][0-9]|3[01])$", ErrorMessage = "Invalid date format. Date should be in YYYY-MM-DD format.")]
    [CustomValidation(typeof(UserEntity), "ValidateBirthday")]
    public DateOnly Birthday { get; set; }

    public DateTime? DateDeletion { get; set; }

    public long? NationalityId { get; set; }

    public virtual ICollection<Ban> Bans { get; set; } = new List<Ban>();

    public virtual ICollection<Chat> ChatRecipients { get; set; } = new List<Chat>();

    public virtual ICollection<Chat> ChatUsers { get; set; } = new List<Chat>();

    public virtual ICollection<Friendship> FriendshipFriends { get; set; } = new List<Friendship>();

    public virtual ICollection<Friendship> FriendshipUsers { get; set; } = new List<Friendship>();

    public virtual Nationality? Nationality { get; set; }

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();

    public virtual Score? Score { get; set; }

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();


    public static ValidationResult ValidateBirthday(DateTime birthday, ValidationContext context)
    {
        if (birthday <= DateTime.Now && birthday >= DateTime.Parse("1940-01-01"))
        {
            return ValidationResult.Success;
        }
        return new ValidationResult("Birthday must be between 1940-01-01 and the current date.");
    }
    public DominoCommon.com.domino.common.Scripts.User ToDomainEntity()
    {
        return new DominoCommon.com.domino.common.Scripts.User
        {
            Email = Email,
            Login = Login
        };
    }
}
