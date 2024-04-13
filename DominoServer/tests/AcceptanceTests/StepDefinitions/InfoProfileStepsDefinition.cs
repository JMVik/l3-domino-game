using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "InfoProfile")]
public class InfoProfileStepsDefinition : BaseStepsDefinition
{
    protected InfoProfileStepsDefinition(ScenarioContext context) : base(context)
    {
    }

    [Given("Un client d'id (.*) est connecté au serveur et logged in")]
    public void GivenLeClientEstLoggedIn(int cliendId)
    {
        ClientMock client = GetClientWithId(cliendId);
        client.IsLoggedIn = true;
    }

    [Given("Un client d'id (.*) est connecté au serveur et n'est pas logged in")]
    public void GivenLeClientNestPasLoggedIn(int cliendId)
    {
        ClientMock client = GetClientWithId(cliendId);
        client.IsLoggedIn = false;
    }

    [When(@"Le client (.*) demande à accéder à ses informations")]
    public async Task WhenLeClientDemandeAAccederASesInformations(int clientId)
    {
        //await SendRequest(MessageFrameHelper.InfoProfileFrame(), GetClientWithId(clientId));
    }

    [Then("Le client (.*) reçoit bien ses informations")]
    public async Task ThenLeClientRecoitBienSesInformations(int clientId)
    {
        IClient client = GetClientWithId(clientId);
        MessageFrame frame = await client.ReceiveAsync();
        //je check que le type de commande est : ResponseFrame
        Check.That(frame.CommandType).Is(FrameCommandType.Response);
        //Check.That(typeof(frame.Message)).Is(typeof(InfoProfileDto)); 
    }

}