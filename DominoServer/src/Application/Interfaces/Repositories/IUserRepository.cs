using Application.Messages.Commands.User;

using DominoCommon.com.domino.common.Scripts.Networking;

using MediatR;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password);
    Task<bool> ExistsByEmail(string email);
    Task<bool> ExistsByLogin(string email);
    Task<User?> Login(string login, string password);

    Task<User> GetById(long  id);

    Task<Unit> UpdateProfile(UpdateUserInfoCommand command);
}
