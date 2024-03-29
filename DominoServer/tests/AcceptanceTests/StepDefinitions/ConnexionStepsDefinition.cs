using Application.Interfaces;

using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Connexion")]
public class ConnexionStepsDefinition : BaseStepsDefinition
{
    private readonly TcpServerMock tcpServerMock;
    
    public ConnexionStepsDefinition(ScenarioContext context) : base(context)
    {
        context.Set(true, ServiceCollectionBuilder.MockIMessageHandler);
        context.Set(true, ServiceCollectionBuilder.DontMockIClientManager);
        ReplaceTestEnvironment();
        tcpServerMock = (GetService<ITcpServer>() as TcpServerMock)!;
    }

    [Given("Le serveur a encore de la place pour (.*) personne")]
    public void GivenLeServeurAEncoreDeLaPlacePourPersonne(int maxClients)
    {
        GetService<IClientManager>().ConfigureMaxClients(maxClients);
        Check.That(GetService<IClientManager>().HasEnoughSpaceForAnotherClient()).IsTrue();
    }

    [Given("Le serveur n'a plus de place")]
    public void GivenLeServeurNaPlusDePlace()
    {
        GetService<IClientManager>().ConfigureMaxClients(0);
        Check.That(GetService<IClientManager>().HasEnoughSpaceForAnotherClient()).IsFalse();
    }

    [Given("Un client est connecté au serveur")]
    public void GivenUnClientEstConnecteAuServeur()
    {
        ClientMock client = new();
        Clients.Add(client);
        GetService<IClientManager>().HandleNewClient(client);
    }

    [When("Un client se connecte")]
    public async Task WhenUnClientSeConnecte()
    {
        ClientMock client = new();
        Clients.Add(client);
        tcpServerMock.SetNewClient(client);
        tcpServerMock.SetClientWantsToConnectReturns([true, false]);
        await WaitOneCycle();
    }

    [When("Le client se déconnecte")]
    public async Task WhenLeClientSeDeconnecte()
    {
        Clients[0].IsConnectedReturns = false;
        await WaitOneCycle();
    }

    [When("Le client envoie une requête au serveur")]
    public async Task WhenLeClientEnvoieUneRequeteAuServeur()
    {
        Clients[0].ReceiveAsyncReturns = new MessageFrame(FrameCommandType.Connexion, 1, Guid.NewGuid(), "Tqt");
        await WaitOneCycle();
    }

    [Then("Le client n'est plus connecté au serveur")]
    public async Task ThenLeClientNestPlusConnecteAuServeur()
    {
        await WaitOneCycle();
        Check.That(GetService<IClientManager>().HasEnoughSpaceForAnotherClient()).IsTrue();
    }
    
    [Then("Le serveur accepte sa connexion")]
    public void ThenLeServeurAccepteSaConnexion()
    {
        Check.That(tcpServerMock.RejectConnectionAsyncCalled).IsFalse();
        Check.That(tcpServerMock.AcceptTcpClientAsyncCalled).IsTrue();
    }

    [Then("Le client reçoit son token")]
    public async Task ThenLeClientRecoitSonToken()
    {
        await WaitOneCycle();
        Check.That(Clients[0].FrameSended!.CommandType).IsEqualTo(FrameCommandType.TokenAndIdSharing);
        TokenAndIdDto dto = Clients[0].FrameSended!.Message.FromJsonToObject<TokenAndIdDto>();
        Check.That(dto.Token).IsNotEqualTo("");
    }

    [Then("Le serveur refuse sa connexion")]
    public async Task ThenLeServeurRefuseSaConnexion()
    {
        await WaitOneCycle();
        Check.That(tcpServerMock.RejectConnectionAsyncCalled).IsTrue();
    }

    [Then("La requête est bien lue par le serveur")]
    public async Task ThenLaRequeteEstBienLueParLeServeur()
    {
        await WaitOneCycle();
        await WaitOneCycle(); // Magic but needed
        MessageFrameHandlerMock mock = (GetService<IMessageFrameHandler>() as MessageFrameHandlerMock)!;
        Check.That(mock.CommandTypeWasCalled(FrameCommandType.Connexion)).IsTrue();
    }
}