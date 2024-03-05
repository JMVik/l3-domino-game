using CommonTests.Fixtures;
using Web;
using Web.interfaces;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Connexion")]
public class ConnexionStepsDefinition : BaseStepsDefinition
{
    private Server? server;
    private readonly ClientManagerMock clientManagerMock;
    private readonly TcpServerMock tcpServerMock;

    public ConnexionStepsDefinition(ScenarioContext context) : base(context)
    {
        clientManagerMock = (GetService<IClientManager>() as ClientManagerMock)!;
        tcpServerMock = (GetService<ITcpServer>() as TcpServerMock)!;
    }

    [Given(@"Le serveur est en écoute sur le port (.*)")]
    public void GivenLeServeurEstEnEcouteSurLePort(int port)
    {
        server = new Server(TestEnvironment.ServiceProvider, port, 2);
    }

    [Given(@"Le serveur a encore de la place")]
    public void GivenLeServeurAEncoreDeLaPlace()
    {
        clientManagerMock.HasEnoughSpaceForAnotherClientReturns = true;
    }

    [Given(@"Le serveur n'a plus de place")]
    public void GivenLeServeurNaPlusDePlace()
    {
        clientManagerMock.HasEnoughSpaceForAnotherClientReturns = false;
    }

    [When(@"Un utilisateur se connecte")]
    public async Task WhenUnUtilisateurSeConnecte()
    {
        await server!.StartAsync(CancellationToken.None);
    }

    [Then(@"Le serveur accepte sa connexion")]
    public void ThenLeServeurAccepteSaConnexion()
    {
        Check.That(tcpServerMock.RejectConnectionAsyncCalled).IsFalse();
        Check.That(tcpServerMock.AcceptTcpClientAsyncCalled).IsTrue();
    }

    [Then(@"Le serveur refuse sa connexion")]
    public void ThenLeServeurRefuseSaConnexion()
    {
        Check.That(tcpServerMock.RejectConnectionAsyncCalled).IsTrue();
    }
}