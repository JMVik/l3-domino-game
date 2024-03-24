using Application.Common;
using Application.Exceptions;
using Application.Interfaces.Repositories;

using DominoCommon.com.domino.common.Scripts;

using MediatR;

namespace Application.Commands;

public class ConnectUserCommand : ICommand
{
    public required string Password { get; set; }
    public required string Login { get; set; }
}

public class ConnectUserCommandHandler(IUserRepository userRepository) : ICommandHandler<ConnectUserCommand, Unit>
{
    public async Task<Unit> Handle(ConnectUserCommand request, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsByLogin(request.Login))
        {
            throw new UserNotExistingException("No user with this login exists");
        }

        string? Email = await userRepository.GetUserEmailByLogin(request.Login); // Doit-on générer une exception ici ?

        User user = new()
        {
            Email = Email,
            Login = request.Login
        };

        await userRepository.Connect(user, request.Password);
        
        return Unit.Value;
    }
}