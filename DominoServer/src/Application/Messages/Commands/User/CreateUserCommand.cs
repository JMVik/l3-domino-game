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
    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmail(request.Email))
        {
            throw new UserAlreadyExistException("User with this email already exists");
        }

        if (await userRepository.ExistsByLogin(request.Login))
        {
            throw new UserAlreadyExistException("User with this login already exists");
        }

        User user = new(request.Email, request.Login);
        await userRepository.Create(user, request.Password, request.Birthdate);

        return Unit.Value;
    }
}