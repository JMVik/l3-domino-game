using Infrastructure.Exceptions;
using Infrastructure.Services;

namespace UnitTests;

public class TokenManagerTests
{
    [Fact]
    public void ValidAddToken()
    {
        TokenManager tm = new();
        int idTest = 9;
        Guid tokenTest = Guid.NewGuid();
        tm.AddToken(idTest, tokenTest);

        Check.That(tm.TokenDict.ContainsKey(idTest));
        Check.That(tm.TokenDict.ContainsValue(tokenTest));
    }

    [Fact]
    public void ValidRemoveToken()
    {
        TokenManager tm = new();
        int idTest = 9;
        Guid tokenTest = Guid.NewGuid();
        tm.AddToken(idTest, tokenTest);
        tm.RemoveToken(idTest);

        Check.That(!tm.TokenDict.ContainsKey(idTest));
        Check.That(!tm.TokenDict.ContainsValue(tokenTest));
    }

    [Fact]
    public void InvalidAddToken()
    {
        TokenManager tm = new();
        int idTest = 9;
        Guid tokenTest = Guid.NewGuid();
        tm.AddToken(idTest, tokenTest);

        Check.ThatCode(() => tm.AddToken(idTest, tokenTest))
            .Throws<PlayerIdAlreadyHaveTokenException>()
            .WithMessage("This Id has already a token");
    }
}
