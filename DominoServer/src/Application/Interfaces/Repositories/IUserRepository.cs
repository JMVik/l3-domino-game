using Application.Messages.Commands.User;

using Domain;

using MediatR;

namespace Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User> Create(User user, string password, DateTime birthdate);
    Task<bool> ExistsByEmail(string email);
    Task<bool> ExistsByLogin(string login);
    Task<User?> Login(string login, string password);
    Task<User> GetById(long id);
    Task<User> UpdateProfile(User user, string pseudo, DateTime birthdate, string nationality);
    Task<User> GetByLogin(string login);
    Task UpdateScore(User user, int newScore);
}
