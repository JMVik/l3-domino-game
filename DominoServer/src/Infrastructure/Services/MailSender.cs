using Application.Interfaces;

namespace Infrastructure.Services;

public class MailSender : IMailSender
{
    public Task SendResetPasswordMail(string code, string to)
    {
        throw new NotImplementedException();
    }
}