using System.Data;

using Application.Interfaces.Managers;

using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Game")]
public class GameStepsDefinition : BaseStepsDefinition
{
    protected GameStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [When("Le client (.*) se met prêt dans la game")]
    public async Task WhenLeClientSeMetPretDansLaGame(int clientId)
    {
        await SendRequest(MessageFrameBuilder.ReadyInGameFrame(), GetClientWithId(clientId));
    }
    
    [Then("Le client (.*) est prêt dans la game")]
    public void ThenLeClientEstPretDansLaGame(int clientId)
    {
        ClientMock mock = GetClientWithId(clientId);
        Check.That(GetService<IGameManager>().GetById(GameId).Players.First(gp => gp.Id == mock.User!.Id).IsReady).IsTrue();
    }

    [Then("Un timer est envoyé aux clients pour indiquer que la game commence")]
    public void ThenUnTimerEstEnvoyeAuxClientsPourIndiquerQueLaGameCommence()
    {
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.GameStartingTimer);
            TimerDto dto = frame.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(IGameManager.GameTimerStarting);
        }
    }
}