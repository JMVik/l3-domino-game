using Application.Interfaces;

namespace CommonTests.Fixtures;

public class MailSenderMock : IMailSender
{
    public List<string> MailsSended { get; } = [];

    public Task SendResetPasswordMail(string code, string to)
    {
        MailsSended.Add(to);
        return Task.CompletedTask;
    }
}