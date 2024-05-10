using Application.Interfaces.Managers;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Chat")]
public class ChatStepsDefinition : BaseStepsDefinition
{
    private const string Message = "HelloWorld!";
    private ClientMock? clientSender;
    
    protected ChatStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [When("Le client d'id (.*) demande à se connecter au chat global")]
    public async Task WhenLeClientDidDemandeASeConnecterAuChatGlobal(int clientId)
    {
        await SendRequest(MessageFrameBuilder.JoinGlobalChatFrame(), GetClientWithId(clientId));
    }

    [When("Le client (.*) demande à se déconnecter du chat global")]
    public async Task WhenLeClientDemandeASeDeconnecterDuChatGlobal(int clientId)
    {
        await SendRequest(MessageFrameBuilder.LeaveGlobalChatFrame(), GetClientWithId(clientId));
    }

    [When("Le client d'id (.*) envoie un message dans le chat global")]
    public async Task WhenLeClientDidEnvoieUnMessageDansLeChatGlobal(int clientId)
    {
        SendChatMessageDto dto = new()
        {
            ChatId = GetService<IChatManager>().GlobalChatId,
            Message = Message
        };
        clientSender = GetClientWithId(clientId);
        await SendRequest(MessageFrameBuilder.SendMessageFrame(dto), clientSender);
    }

    [Then("Le client (.*) est bien connecté au chat global")]
    public void ThenLeClientEstBienConnecteAuChatGlobal(int clientId)
    {
        Check.That(GetService<IChatManager>().ClientIsInChat(GetClientWithId(clientId), GetService<IChatManager>().GlobalChatId)).IsTrue();
    }

    [Then("Tous les clients connectés au chat global le reçoivent sauf le client (.*)")]
    public void ThenTousLesClientsConnecteAuChatGlobalLeRecoivent(int clientId)
    {
        foreach (ClientMock client in Clients)
        {
            if (client.Id == clientId) continue;
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.ReceiveChatMessage);
            ReceiveChatMessageDto dto = frame.GetObjectFromMessage<ReceiveChatMessageDto>();
            Check.That(dto.Message).IsEqualTo(Message);
            Check.That(dto.ChatId).IsEqualTo(GetService<IChatManager>().GlobalChatId);
            Check.That(dto.Sender).IsEqualTo(clientSender!.User!.Login);
        }
    }

    [Then("Le client (.*) est bien déconnecté du chat global")]
    public void ThenLeClientEstBienDeconnecteDuChatGlobal(int clientId)
    {
        Check.That(GetService<IChatManager>().ClientIsInChat(GetClientWithId(clientId), GetService<IChatManager>().GlobalChatId));
    }
}