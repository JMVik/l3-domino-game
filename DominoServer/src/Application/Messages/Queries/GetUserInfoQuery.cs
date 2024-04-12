using Application.Common;
using Application.Exceptions.Connection;
using Application.Interfaces;
using Application.Interfaces.Repositories;

using DominoCommon.com.domino.common.Scripts;

namespace Application.Messages.Queries;
public class GetUserInfoQuery : IQuery<User>
{
    public required IClient Client { get; set; }
}


public class GetUserInfoQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserInfoQuery, User>
{

    public async Task<User> Handle(GetUserInfoQuery request, CancellationToken cancellationToken)
    {
        if (!request.Client.IsLoggedIn)
        {
            throw new ClientNotLoggedInException("Client is not logged in yet");
        }

        //réccupérer les infos de la bdd et les placer dans les attributs de request

        return await userRepository.GetById(request.Client.User!.Id);
    }


}
