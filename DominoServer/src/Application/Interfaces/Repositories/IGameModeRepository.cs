using Domain.Game;

namespace Application.Interfaces.Repositories;

public interface IGameModeRepository
{
    Task<string> Create(string name);
    Task<string> GetById(long id);
}
