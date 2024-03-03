using System.Net.Sockets;
using Web.interfaces;

namespace CommonTests.Fixtures;

public class TcpServerMock : ITcpServer
{
    private static readonly bool[] returnsRunning = { true, false };
    private int returnsCount = 0;

    public bool StartListeningCalled { get; private set; }
    public bool RejectConnectionAsyncCalled { get; private set; }
    public bool AcceptTcpClientAsyncCalled { get; private set; }

    public void StartListening(int port)
    {
        StartListeningCalled = true;
    }

    public Task<TcpClient> AcceptTcpClientAsync()
    {
        AcceptTcpClientAsyncCalled = true;
        return Task.FromResult(new TcpClient());
    }

    public bool Running()
    {
        return returnsRunning[returnsCount++];
    }

    public bool ClientWantsToConnect()
    {
        return true;
    }

    public Task RejectConnectionAsync()
    {
        RejectConnectionAsyncCalled = true;
        return Task.CompletedTask;
    }
}
