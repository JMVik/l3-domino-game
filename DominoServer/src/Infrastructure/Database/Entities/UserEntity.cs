using System.ComponentModel.DataAnnotations;
using DominoCommon.com.domino.common.Scripts;
using Infrastructure.Database.Entities.JoinEntities;
using Infrastructure.DatabaseDbFirst.Entities;

namespace Infrastructure.Database.Entities;

public class UserEntity
{
    public long Id { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public required string Email { get; set; }

    [StringLength(255, MinimumLength = 8)]
    [RegularExpression("^(?=.*[A-Za-z])(?=.*\\d)(?=.*[^A-Za-z0-9]).{8,}$", ErrorMessage = "Password must be at least 8 characters long and contain at least one letter, one digit, and one special character.")]
    public required string Password { get; set; }

   
    [RegularExpression("^[A-Za-z]+[A-Za-z0-9]*$", ErrorMessage = "Invalid login format.")]
    public required string Login { get; set; }

    //public required DateTime DateSignup { get; set; }
    public DateTime DateSignup { get; set; }

    //public required string UserAvatar { get; set; }
    public string UserAvatar { get; set; }

    [DataType(DataType.Date)]
    [RegularExpression("^((19|20)\\d\\d)-(0?[1-9]|1[012])-(0?[1-9]|[12][0-9]|3[01])$", ErrorMessage = "Invalid date format. Date should be in YYYY-MM-DD format.")]
    [CustomValidation(typeof(UserEntity), "ValidateBirthday")]
    public DateTime Birthday { get; set; }

    public DateTime? DateDeletion { get; set; }

    public static ValidationResult ValidateBirthday(DateTime birthday, ValidationContext context)
        {
            if (birthday <= DateTime.Now && birthday >= DateTime.Parse("1940-01-01"))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult("Birthday must be between 1940-01-01 and the current date.");
        }


    public UserEntity()
    {
        Games = new HashSet<GameEntity>();
    }

    public ICollection<GameEntity> Games { get; set; }

    public virtual List<UserGameEntity> UserGames { get; set; }

    public DominoCommon.com.domino.common.Scripts.User ToDomainEntity()
    {
        return new DominoCommon.com.domino.common.Scripts.User
        {
            Email = Email,
            Login = Login
        };
    }
}
