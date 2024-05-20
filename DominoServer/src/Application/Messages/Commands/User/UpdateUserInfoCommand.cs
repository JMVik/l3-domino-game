using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Repositories;

using MediatR;

namespace Application.Messages.Commands.User;

using Domain;

public class UpdateUserInfoCommand : ICommand<User>
{
    public required string Pseudo { get; set; }
    public required DateTime Birthdate { get; set; }
    public required string Nationality { get; set; }
    public required IClient Client { get; set; }
}

public class UpdateUserInfoCommandHandler(IUserRepository userRepository) : ICommandHandler<UpdateUserInfoCommand, User>
{
    public async Task<User> Handle(UpdateUserInfoCommand request, CancellationToken cancellationToken)
    {
        return await userRepository.UpdateProfile(request.Client.User!, request.Pseudo, request.Birthdate, request.Nationality);
    }
}
