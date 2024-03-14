namespace Application.Interfaces;

public interface IClient
{
    int Read(byte[] buffer, int offset, int count);
    bool IsConnected();
}
