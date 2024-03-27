using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password);
    Task<bool> ExistsByEmail(string email);
    Task<bool> ExistsByLogin(string email);
    Task<string?> GetUserEmailByLogin(string login);
    Task<User?> Login(string login, string password);
}
