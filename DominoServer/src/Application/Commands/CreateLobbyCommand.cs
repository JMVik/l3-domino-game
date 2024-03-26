using Application.Common;
using Application.Exceptions;
using Application.Interfaces.Repositories;
using DominoCommon.com.domino.common.Scripts;

using MediatR;

namespace Application.Commands;

public class CreateLobbyCommand : ICommand
{
    public long CreatorId { get; set; }
    public int NumberOfPlayer { get; set; }
    public List<User> PlayersInLobby { get; set; }
}

public class CreateLobbyCommandHandler(ILobbyRepository lobbyRepository) : ICommandHandler<CreateLobbyCommand, Unit>
{
    public async Task<Unit> Handle(CreateLobbyCommand request, CancellationToken cancellationToken)
    {
        if (await lobbyRepository.UserHasAlreadyCreateALobby(request.CreatorId))
        {
            throw new UserAlreadyCreatedALobby("User already created a lobby");
        }

        Lobby lobby = new()
        {
            CreatorId = request.CreatorId,
            NumberOfPlayer = request.NumberOfPlayer
        };

        await lobbyRepository.Create(lobby);
        
        return Unit.Value;
    }
}