using Application.Common;
using Application.Exceptions.Connection;
using Application.Interfaces.Repositories;

using MediatR;

namespace Application.Messages.Commands.User;

using Domain;
using System.Text.RegularExpressions;

public class CreateUserCommand : ICommand
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Login { get; set; }
    public required DateTime Birthdate { get; set; }
}

public class CreateUserCommandHandler(IUserRepository userRepository) : ICommandHandler<CreateUserCommand, Unit>
{
    private const string passwordPattern = @"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{8,}$"; // at least one letter, one number, and 8 characters
    private const string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmail(request.Email))
        {
            throw new UserAlreadyExistException("User with this email already exists");
        }

        if (!Regex.IsMatch(request.Email, emailPattern))
        {
            throw new InvalidRegexEmailException("Email format is invalid.");
        }

        if (await userRepository.ExistsByLogin(request.Login))
        {
            throw new UserAlreadyExistException("User with this login already exists");
        }

        if (request.Login.Length < 2 || request.Login.Length > 20)
        {
            throw new LoginTooLongException("Login is too long. It must be between 2 and 20 characters");
        }

        if (!Regex.IsMatch(request.Password, passwordPattern))
        {
            throw new InvalidRegexPasswordException("Password is invalid. It must be at least 8 characters long and contain at least one letter and one number.");
        }

        User user = new(request.Email, request.Login);
        await userRepository.Create(user, request.Password, request.Birthdate);

        return Unit.Value;
    }
}