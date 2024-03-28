using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using MediatR;

namespace Application.Messages.Commands.User;

public class LogoutUserCommand : ICommand
{
    public required IClient Client { get; set; }
}

public class LogoutUserCommandHandler(IUserRepository userRepository) : ICommandHandler<LogoutUserCommand, Unit>
{
    public async Task<Unit> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        if (!request.Client.IsLoggedIn)
        {
            throw new ClientAlreadyLogoutException("Client isn't logged in");
        }

        request.Client.IsLoggedIn = false;
        request.Client.User = null;

        await Task.CompletedTask;

        return Unit.Value;
    }
}