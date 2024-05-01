using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;

using MediatR;

namespace Application.Messages.Commands.User;

public class LogoutUserCommand(IClient client) : ICommand
{
    public IClient Client { get; set; } = client;
}

public class LogoutUserCommandHandler(ITokenManager tokenManager) : ICommandHandler<LogoutUserCommand, Unit>
{
    public Task<Unit> Handle(LogoutUserCommand request, CancellationToken cancellationToken)
    {
        tokenManager.RemoveTokenForClient(request.Client);
        request.Client.IsLoggedIn = false;
        request.Client.User = null;
        return Task.FromResult(Unit.Value);
    }
}