using Application.Common;
using Application.Exceptions.Connection;
using Application.Interfaces.Repositories;

using MediatR;

namespace Application.Messages.Commands.User;

using DominoCommon.com.domino.common.Scripts;

public class CreateUserCommand : ICommand
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string Login { get; set; }
}

public class CreateUserCommandHandler(IUserRepository userRepository) : ICommandHandler<CreateUserCommand, Unit>
{
    public async Task<Unit> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await userRepository.ExistsByEmail(request.Email))
        {
            throw new UserAlreadyExistException("User with this email already exists");
        }

        User user = new()
        {
            Email = request.Email,
            Login = request.Login
        };

        await userRepository.Create(user, request.Password);

        return Unit.Value;
    }
}