using Application.Common;
using Application.Exceptions.Connection;
using Application.Interfaces;
using Application.Interfaces.Repositories;
using Application.Messages.Commands.User;
using DominoCommon.com.domino.common.Scripts;
using MediatR;
using System.Runtime.CompilerServices;

namespace Application.Messages.Commands.User;

public class UpdateUserInfoCommand : ICommand<Unit>
{
    public required string? Pseudo { get; set; }
    public required string? Email { get; set; }
    public required IClient Client { get; set; }
}




public class UpdateUserInfoCommandHandler(IUserRepository userRepository) : ICommandHandler<UpdateUserInfoCommand, Unit>
{
    public async Task<Unit> Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken)
    {
        Unit unit;
        if (!request.Client.IsLoggedIn)
        {
            throw new ClientNotLoggedInException("Client is not logged in yet");
        }

        await userRepository.UpdateProfile(request);
        return unit;
    }
}
