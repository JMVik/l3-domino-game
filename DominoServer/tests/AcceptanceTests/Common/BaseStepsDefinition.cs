using Application.Common;
using Application.Interfaces;
using Application.Interfaces.Managers;
using CommonTests.ExtensionMethods;
using CommonTests.Fixtures;

using Domain;
using DominoCommon.com.domino.common.Scripts.Domain;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

using Infrastructure.Database;
using Infrastructure.Database.Entities;
using Infrastructure.Services;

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
    protected Lobby? Lobby { get; set; }
    private Task? ServerTask { get; set; }
    private CancellationTokenSource CancellationTokenSource { get; } = new();

    protected BaseStepsDefinition(ScenarioContext context)
    {
        Context = context;
    }

    [Given("Le serveur est en écoute sur le port (.*)")]
    public void GivenLeServeurEstEnEcouteSurLePort(int port)
    {
        Server = new Server(TestEnvironment.ServiceProvider, port, 4);
        ServerTask = Server.StartAsync(CancellationTokenSource.Token);
    }

    [Given("Un client d'id (.*) connecté au serveur")]
    public void GivenUnClientDidConnecteAuServeur(int clientId)
    {
        ClientMock client = new(clientId);
        Clients.Add(client);
        GetService<IClientManager>().HandleNewClient(client);
    }

    [Given("Un client d'id (.*) connecté au serveur et logged in")]
    public void GivenUnClientDidConnecteAuServeurEtLoggedIn(int clientId)
    {
        ClientMock client = CreateClientMockLoggedIn(clientId);
        UserEntity entity = new()
        {
            Email = client.User!.Email,
            Login = client.User!.Login,
            Password = "GoodPassword!"
        };
        DbContext.Users.Add(entity);
        DbContext.SaveChanges();
        client.User!.Id = entity.Id;
        Clients.Add(client);
        GetService<IClientManager>().HandleNewClient(client);
    }

    [Given("Deux clients d'id (.*) et (.*) sont connectés et logged in")]
    public void GivenDeuxClientsDidEtSontConnectesEtLoggedIn(int clientId1, int clientId2)
    {
        GivenUnClientDidConnecteAuServeurEtLoggedIn(clientId1);
        GivenUnClientDidConnecteAuServeurEtLoggedIn(clientId2);
    }
    
    [Given(@"Trois clients d'id (.*), (.*) et (.*) sont connectés et logged in")]
    public void GivenTroisClientsDidEtSontConnectesEtLoggedIn(int clientId1, int clientId2, int clientId3)
    {
        GivenUnClientDidConnecteAuServeurEtLoggedIn(clientId1);
        GivenUnClientDidConnecteAuServeurEtLoggedIn(clientId2);
        GivenUnClientDidConnecteAuServeurEtLoggedIn(clientId3);
    }

    [Given("Le client (.*) a rejoint le lobby")]
    public void GivenLeClientARejointLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().AddPlayerToLobby(client, Lobby!.Id);
    }

    [Given("Le client (.*) a déjà un lobby avec (.*) places")]
    public void GivenLeClientADejaUnLobbyAvecPlaces(int clientId, int maxNumberOfPlayers)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().CreateLobby(client, maxNumberOfPlayers);
        Lobby = GetService<ILobbyManager>().GetLobbyForClient(client);
        Check.That(Lobby).IsNotNull();
    }

    [Given("Le client (.*) est déjà prêt")]
    public void GivenLeClientEstDejaPret(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().ReadyPlayerStateChange(client, Lobby!.Id);
    }

    [Given("Les clients (.*) et (.*) sont prêts")]
    public void GivenLesClientsEtSontPrets(int clientId1, int clientId2)
    {
        GivenLeClientEstDejaPret(clientId1);
        GivenLeClientEstDejaPret(clientId2);
    }

    [Then(@"Le client (.*) reçoit une erreur de type ""([^""]*)""")]
    public void ThenLeClientRecoitUneErreurDeType(int clientId, string error)
    {
        VerifyBadResultForClient(GetClientWithId(clientId), error.ToErrorType());
    }

    [Then("Le client (.*) reçoit une confirmation")]
    public void ThenLeClientRecoitUneConfirmation(int clientId)
    {
        VerifyOkResultForClient<ResponseDto>(GetClientWithId(clientId));
    }

    protected async Task SendRequest(MessageFrame frame, IClient client)
    {
        await GetService<IMessageFrameHandler>().HandleAsync(frame, client);
    }

    protected static async Task WaitOneCycle()
    {
        await Task.Delay(TcpServerMock.ThreadSleepTime + 1);
    }

    protected static void VerifyBadResultForClient(ClientMock client, ErrorTypes error)
    {
        ResponseDto dto = client.FrameSended!.GetObjectFromMessage<ResponseDto>();
        Check.That(dto.OkResult).IsFalse();
        Check.That(dto.ErrorType).IsEqualTo(error);
    }

    protected static T VerifyOkResultForClient<T>(ClientMock client) where T : ResponseDto
    {
        T obj = client.FrameSended!.GetObjectFromMessage<T>();
        Check.That(obj.OkResult).IsTrue();
        return obj;
    }

    protected T GetService<T>()
    {
        var service = (T?)TestEnvironment.ServiceProvider.GetService(typeof(T));
        return service is null ? throw new Exception($"No service of type {typeof(T).Name} was found.") : service;
    }

    protected U GetService<T, U>() where U : class
    {
        return (GetService<T>() as U)!;
    }

    protected void ReplaceTestEnvironment()
    {
        Context.Set(TestEnvironment.BuildScope(ServiceCollectionBuilder.BuildServices(Context)));
    }

    protected void RegisterHandlers()
    {
        GetService<MessageFrameHandlers>().RegisterHandlers();
    }

    protected ClientMock GetClientWithId(int id) => Clients.First(c => c.Id == id);

    protected static ClientMock CreateClientMockLoggedIn(int clientId)
        => new(clientId)
        {
            IsLoggedIn = true,
            User = new User
            {
                Login = $"Client{clientId}",
                Email = $"client{clientId}@user.com"
            }
        };

    [AfterScenario]
    public async Task FinishScenario()
    {
        await CancellationTokenSource.CancelAsync();
        await (ServerTask ?? Task.CompletedTask);
    }
}