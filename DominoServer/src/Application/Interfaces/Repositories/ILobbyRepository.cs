using DominoCommon.com.domino.common.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.Repositories;

public interface ILobbyRepository
{
    Task<Lobby> Create(Lobby lobby);
    Task<List<Lobby>> GetLobbies();
    Task<bool> UserHasAlreadyCreateALobby(long creatorId);
}
