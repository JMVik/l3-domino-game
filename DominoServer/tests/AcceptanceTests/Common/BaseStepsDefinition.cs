using Application.Common;
using Application.Interfaces;

using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.Networking;
using Infrastructure.Database;
using Web;
namespace AcceptanceTests.Common;

[Binding]
public class BaseStepsDefinition
{
    protected ScenarioContext Context { get; }
    protected TestEnvironment TestEnvironment => Context.Get<TestEnvironment>();
    protected Server? Server { get; set; }
    protected List<ClientMock> Clients { get; set; } = [];
    protected ApplicationDbContext DbContext => GetService<ApplicationDbContext>();
    protected IMessageDispatcher Dispatcher => GetService<IMessageDispatcher>();
    private Task? ServerTask { get; set; }
    private CancellationTokenSource CancellationTokenSource { get; } = new();

    protected BaseStepsDefinition(ScenarioContext context)
    {
        Context = context;
    }

    [Given("Le serveur est en écoute sur le port (.*)")]
    public void GivenLeServeurEstEnEcouteSurLePort(int port)
    {
        Server = new Server(TestEnvironment.ServiceProvider, port, 2);
        ServerTask = Server.StartAsync(CancellationTokenSource.Token);
    }

    [Given("Un client est connecté au serveur")]
    public void GivenUnClientEstConnecteAuServeur()
    {
        ClientMock client = new();
        Clients.Add(client);
        GetService<IClientManager>().HandleNewClient(client);
    }

    protected async Task SendRequest(MessageFrame frame, IClient client)
    {
        await GetService<IMessageFrameHandler>().HandleAsync(frame, client);
    }

    protected static async Task WaitOneCycle()
    {
        await Task.Delay(TcpServerMock.ThreadSleepTime + 1);
    }

    protected T GetService<T>()
    {
        var service = (T?)TestEnvironment.ServiceProvider.GetService(typeof(T));
        return service is null ? throw new Exception($"No service of type {typeof(T).Name} was found.") : service;
    }

    protected void ReplaceTestEnvironment()
    {
        Context.Set(TestEnvironment.BuildScope(ServiceCollectionBuilder.BuildServices(Context)));
    }

    [AfterScenario]
    public async Task FinishScenario()
    {
        await CancellationTokenSource.CancelAsync();
        await (ServerTask ?? Task.CompletedTask);
    }
}