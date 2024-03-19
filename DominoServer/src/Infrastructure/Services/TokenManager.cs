using Infrastructure.Exceptions;

namespace Infrastructure.Services;

public class TokenManager
{
    public Dictionary<int, Guid> TokenDict { get; } = [];

    public void AddToken(int id, Guid token)
    {
        if (!TokenDict.TryAdd(id, token))
        {
            throw new PlayerIdAlreadyHaveTokenException("This Id has already a token");
        }
    }

    public void RemoveToken(int id)
    {
        TokenDict.Remove(id);
    }
}
