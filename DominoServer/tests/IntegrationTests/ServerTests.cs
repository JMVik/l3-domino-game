using CommonTests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using NFluent;

namespace IntegrationTests;

public class ServerTests : IDisposable
{
    private readonly IServiceProvider provider;
    private readonly CancellationTokenSource tokenSource;
    private readonly ClientMock clientMock;

    private const string Localhost = "127.0.0.1";

    public ServerTests()
    {
        clientMock = new ClientMock();
        IServiceCollection services = new ServiceCollection();
        Web.Program.ConfigureServices(services);
        provider = services.BuildServiceProvider();
        tokenSource = new CancellationTokenSource();
    }

    [Fact]
    public void ClientConnectToServer()
    {
        const int port = 50000;
        tokenSource.CancelAfter(new TimeSpan(0, 0, 2));
        Task task = Web.Program.StartServerAsync(provider, port, tokenSource.Token, 1);
        Check.ThatCode(async () => await clientMock.ConnectToServerAsync(Localhost, port)).DoesNotThrow();
        Check.That(clientMock.TcpClient.Connected).IsTrue();
        Check.ThatCode(async () => await task).DoesNotThrow();
    }

    [Fact]
    public async Task ClientRejectedFromServer()
    {
        const int port = 50001;
        tokenSource.CancelAfter(new TimeSpan(0, 0, 2));
        Task task = Web.Program.StartServerAsync(provider, port, tokenSource.Token, 0);
        Check.ThatCode(async () => await clientMock.ConnectToServerAsync(Localhost, port)).DoesNotThrow();
        await Task.Delay(500);
        Check.That(clientMock.IsConnected()).IsFalse();
        Check.ThatCode(async () => await task).DoesNotThrow();
    }

    public void Dispose()
    {
        if (tokenSource.IsCancellationRequested) return;
        tokenSource.Cancel();
        GC.SuppressFinalize(this);
    }
}
