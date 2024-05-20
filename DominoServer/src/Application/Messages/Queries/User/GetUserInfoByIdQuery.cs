using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Repositories;

namespace Application.Messages.Queries.User;

using Application.Exceptions.Connection;
using Domain;

public class GetUserInfoByIdQuery(long id) : IQuery<User>
{
    public long Id { get; set; } = id;
}

public class GetUserInfoByIdQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserInfoByIdQuery, User>
{
    public async Task<User> Handle(GetUserInfoByIdQuery request, CancellationToken cancellationToken)
    {
        if (!await userRepository.ExistsById(request.Id))
        {
            throw new UserNotExistingException("User not found");
        }
        return await userRepository.GetById(request.Id);
    }
}
