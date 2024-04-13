using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "ServerUpdate")]
public class ServerUpdateStepsDefinition : BaseStepsDefinition
{
    protected ServerUpdateStepsDefinition(ScenarioContext context) : base(context)
    {
        GetService<ITcpServer, TcpServerMock>().ThreadSleepActive = false;
    }

    [When("Le timer d'avant partie arrive à terme")]
    public async Task WhenLeTimerDavantPartieArriveATerme()
    {
        GetService<IChronometer, ChronometerMock>().GetTimedElapsedReturns = new TimeSpan(0, 0, 0, ITimerManager.LobbyTimerAtLeastOneReady);
        await WaitOneCycle();
    }

    [Then("Les clients reçoivent l'information du début de partie")]
    public async Task ThenLesClientsRecoiventLinformationDuDebutDePartie()
    {
        await WaitOneCycle();
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<string> dto = VerifyOkResultForClient<ResponseObjectDto<string>>(client);
            Check.That(dto.Object).IsEqualTo("Game starts");
        }
    }
}
