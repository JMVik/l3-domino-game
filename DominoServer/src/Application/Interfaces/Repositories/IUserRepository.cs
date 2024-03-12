using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password);
    Task<bool> ExistsByEmail(string email);
}
