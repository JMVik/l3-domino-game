namespace Application.Interfaces;

public interface ITokenManager
{ 
    Guid GenerateTokenForClient(IClient client);
    Guid GetTokenForClient(IClient client);
    void RemoveTokenForClient(IClient client);
}
