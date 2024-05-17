using Application.Messages.Commands.User;

using Domain;

using MediatR;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password);
    Task<bool> ExistsByEmail(string email);
    Task<bool> ExistsByLogin(string login);
    Task<User?> Login(string login, string password);
    Task<User> GetById(long id);
    Task<Unit> UpdateProfile(UpdateUserInfoCommand command);
    Task<User> GetByLogin(string login);
    Task UpdateScore(User user, int newScore);
}
