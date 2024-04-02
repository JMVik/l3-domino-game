using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using MediatR;
using Application.Interfaces.Repositories;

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
            throw new ClientNotLoggedYetException("Client is not logged in yet");
        }

        //réccupérer les infos de la bdd et les placer dans les attributs de request

        return await userRepository.GetById(request.Client.User!.Id);
    }


}
