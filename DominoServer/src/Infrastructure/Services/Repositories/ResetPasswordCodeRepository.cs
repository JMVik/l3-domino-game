using Application.Interfaces.Repositories;

using Infrastructure.Database;
using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services.Repositories;

public class ResetPasswordCodeRepository(ApplicationDbContext dbContext) : IResetPasswordCodeRepository
{
    public async Task Create(string code, string email)
    {
        ResetPasswordCodeEntity entity = new()
        {
            Code = code,
            EmailAddress = email
        };
        await dbContext.ResetPasswordCode.AddAsync(entity);
        await dbContext.SaveChangesAsync();
    }

    public async Task<string?> GetForEmail(string email)
    {
        return (await dbContext.ResetPasswordCode.FirstOrDefaultAsync(r => r.EmailAddress.Equals(email)))?.Code;
    }
}