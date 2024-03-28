using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.User;
using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using Infrastructure.Services;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "MessageHandlers")]
public class MessageHandlersStepsDefinition : BaseStepsDefinition
{
    protected MessageHandlersStepsDefinition(ScenarioContext context) : base(context)
    {
        context.Set(true, ServiceCollectionBuilder.MockIMessageDispatcher);
        ReplaceTestEnvironment();
        GetService<MessageFrameHandlers>().RegisterHandlers();
    }
    
    [When("Le client envoie la requête d'inscription")]
    public async Task WhenLeClientEnvoieLaRequeteDinscription()
    {
        string message = new RegistrationDto().ToJson();
        await GetService<IMessageFrameHandler>().HandleAsync(new MessageFrame(FrameCommandType.Registration, message), new ClientMock());
    }

    [Then("Le serveur gère sa requête")]
    public void ThenLeServeurGereSaRequete()
    {
        MessageDispatcherMock mock = (GetService<IMessageDispatcher>() as MessageDispatcherMock)!;
        Check.That(mock.CommandsCalled).Contains(typeof(CreateUserCommand));
    }
}