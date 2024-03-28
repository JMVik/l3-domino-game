using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.Repositories;

using MediatR;

namespace Application.Messages.Commands.User;

using DominoCommon.com.domino.common.Scripts;

public class LoginUserCommand : ICommand
{
    public required string Login { get; set; }
    public required string Password { get; set; }
    public required IClient Client { get; set; }
}

public class LoginUserCommandHandler(IUserRepository userRepository) : ICommandHandler<LoginUserCommand, Unit>
{
    public async Task<Unit> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Client.IsLoggedIn)
        {
            throw new ClientAlreadyLoggedInException("Client is already logged in");
        }

        if (!await userRepository.ExistsByLogin(request.Login))
        {
            throw new UserNotExistingException("No user with this login exists");
        }

        User? user = await userRepository.Login(request.Login, request.Password);
        if (user is null)
        {
            throw new WrongPasswordException("The password for the user is not correct");
        }

        request.Client.User = user;
        request.Client.IsLoggedIn = true;

        return Unit.Value;
    }
}