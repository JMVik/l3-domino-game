using DominoCommon.com.domino.common.Scripts;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password);
    Task<User> Connect(User user, string password);
    Task<User> Deconnect(User user);
    Task<bool> ExistsByEmail(string email);
    Task<bool> ExistsByLogin(string email);
    Task<string?> GetUserEmailByLogin(string login);
}
