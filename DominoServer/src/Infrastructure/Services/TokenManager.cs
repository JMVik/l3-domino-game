using Infrastructure.Exceptions;

namespace Infrastructure.Services;

public class TokenManager
{
    public Dictionary<int, Guid> TokenDict { get; private set; }

    public TokenManager()
    {
        TokenDict = [];
    }

    public void AddToken(int id, Guid token)
    {
        if (TokenDict.ContainsKey(id))
        {
            throw new IDAlreadyHaveTokenException("This ID has already a token");
        }
        TokenDict.Add(id, token);
    }

    public void RemoveToken(int id)
    {
        TokenDict.Remove(id);
    }
}
