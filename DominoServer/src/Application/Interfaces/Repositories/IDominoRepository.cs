using Domain.Game;

namespace Application.Interfaces.Repositories;

public interface IDominoRepository
{
    Task<Domino> Create(Domino domino);
    Task<Domino> GetById(long id);
}
