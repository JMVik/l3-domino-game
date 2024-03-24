using Application.Common;
using Application.Exceptions;
using Application.Interfaces.Repositories;

using DominoCommon.com.domino.common.Scripts;

using MediatR;

namespace Application.Commands;

public class DeconnectUserCommand : ICommand
{
    public required string Login { get; set; }
}

public class DeconnectUserCommandHandler(IUserRepository userRepository) : ICommandHandler<DeconnectUserCommand, Unit>
{
    public async Task<Unit> Handle(DeconnectUserCommand request, CancellationToken cancellationToken)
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

        await userRepository.Deconnect(user);
        
        return Unit.Value;
    }
}