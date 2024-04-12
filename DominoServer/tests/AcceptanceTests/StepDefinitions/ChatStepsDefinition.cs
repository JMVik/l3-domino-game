using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Chat")]
public class ChatStepsDefinition : BaseStepsDefinition
{
    protected ChatStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given("Le client (.*) est connecté au chat global")]
    public void GivenLeClientEstConnecteAuChatGlobal(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<IChatManager>().ClientJoinChat(client, GetService<IChatManager>().GlobalChatId);
        ThenLeClientEstBienConnecteAuChatGlobal(clientId);
    }

    [When("Le client d'id (.*) demande à se connecter au chat global")]
    public async Task WhenLeClientDidDemandeASeConnecterAuChatGlobal(int clientId)
    {
        await SendRequest(MessageFrameHelper.JoinGlobalChatFrame(), GetClientWithId(clientId));
    }

    [Then("Le client (.*) est bien connecté au chat global")]
    public void ThenLeClientEstBienConnecteAuChatGlobal(int clientId)
    {
        Check.That(GetService<IChatManager>().ClientIsInChat(GetClientWithId(clientId), GetService<IChatManager>().GlobalChatId)).IsTrue();
    }
}