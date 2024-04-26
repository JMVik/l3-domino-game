using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Repositories;

using Domain;

namespace Application.Messages.Queries;

public class GetUserInfoQuery : IQuery<User>
{
    public required IClient Client { get; set; }
}

public class GetUserInfoQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserInfoQuery, User>
{
    public async Task<User> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
    {
        return await userRepository.GetById(request.Client.User!.Id);
    }
}
