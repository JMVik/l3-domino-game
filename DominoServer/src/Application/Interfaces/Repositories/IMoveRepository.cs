using Domain.Game;

namespace Application.Interfaces.Repositories;

public interface IMoveRepository
{
    Task<GameMove> Create(GameMove move);
    Task<GameMove> GetById(long moveId);
}
