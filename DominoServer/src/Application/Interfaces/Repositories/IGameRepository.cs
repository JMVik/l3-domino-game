using Domain.Game;

namespace Application.Interfaces.Repositories;

public interface IGameRepository
{
    Task Save(Game game);
}
