using Application.Interfaces;
using Infrastructure.Exceptions;

namespace Infrastructure.Services;

public class TokenManager
{
    private readonly Dictionary<IClient, Guid> tokens = [];

    public Guid GenerateTokenForClient(IClient client)
    {
        Guid guid = Guid.NewGuid();

        if (!tokens.TryAdd(client, guid))
        {
            throw new ClientAlreadyHaveTokenException("This client has already a token");
        }

        return guid;
    }

    public Guid GetTokenForClient(IClient client)
    {
        return tokens[client];
    }

    public void RemoveTokenForClient(IClient client)
    {
        tokens.Remove(client);
    }
}
