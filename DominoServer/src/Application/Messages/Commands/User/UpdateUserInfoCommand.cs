using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Repositories;

using MediatR;

namespace Application.Messages.Commands.User;

public class UpdateUserInfoCommand : ICommand<Unit>
{
    public required string Pseudo { get; set; }
    public required string Email { get; set; }
    public required IClient Client { get; set; }
}

public class UpdateUserInfoCommandHandler(IUserRepository userRepository) : ICommandHandler<UpdateUserInfoCommand, Unit>
{
    public async Task<Unit> Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken)
    {
        await userRepository.UpdateProfile(request);

        return Unit.Value;
    }
}
