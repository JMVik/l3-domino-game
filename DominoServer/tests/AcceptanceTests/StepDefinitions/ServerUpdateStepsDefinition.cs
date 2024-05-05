using Application.Interfaces;
using Application.Interfaces.Managers;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "ServerUpdate")]
public class ServerUpdateStepsDefinition : BaseStepsDefinition
{
    protected ServerUpdateStepsDefinition(ScenarioContext context) : base(context)
    {
        GetService<ITcpServer, TcpServerMock>().ThreadSleepActive = false;
    }

    [Given("Le timer de la game a débuté")]
    public void GivenLeTimerDeLaGameADebute()
    {
        GetService<IGameManager>().StartTimerForGame(GameId);
    }

    [When("Le timer d'avant partie arrive à terme")]
    public async Task WhenLeTimerDavantPartieArriveATerme()
    {
        GetService<IChronometer, ChronometerMock>().GetTimedElapsedReturns = new TimeSpan(0, 0, 0, ITimerManager.LobbyTimerAtLeastOneReady);
        await WaitOneCycle();
    }

    [When("Le timer du début de partie est arrivé à expiration")]
    public async Task WhenLeTimerDuDebutDePartieEstArriveAExpiration()
    {
        GetService<IChronometer, ChronometerMock>().GetTimedElapsedReturns = new TimeSpan(0, 0, 0, IGameManager.GameTimerStarting);
        await WaitOneCycle();
    }

    [Then("Les clients reçoivent l'information du début de partie")]
    public async Task ThenLesClientsRecoiventLinformationDuDebutDePartie()
    {
        await WaitOneCycle();
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.LobbyTimerUpdated);
            TimerDto dto = frame.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(0);
        }
    }

    [Then("Le lobby est convertit en game")]
    public void ThenLeLobbyEstConvertitEnGame()
    {
        Check.ThatCode(() => GetService<IGameManager>().GetById(Lobby!.Id)).DoesNotThrow();
    }

    [Then("Chaque joueur reçoit une liste de ses domino")]
    public void ThenChaqueJoueurRecoitUneListeDeSesDomino()
    { 
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.DominoDistribution);
            HandDto dto = frame.GetObjectFromMessage<HandDto>();
            Check.That(dto.Dominoes).CountIs(7);
        }
    }

    [Then("Un premier domino est placé automatiquement")]
    public async Task ThenUnPremierDominoEstPlaceAutomatiquement()
    {
        await Task.Delay(1000);
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.PlayerPlays);
            PlayerPlayDto dto = frame.GetObjectFromMessage<PlayerPlayDto>();
            Check.That(dto.PlayActionType).IsEqualTo(PlayActionType.PlaceDomino);
            Check.That(dto.IdUserPlayed).IsStrictlyGreaterThan(0);
        }
    }

    [Then("Chaque joueur savent qui commence à jouer")]
    public void ThenChaqueJoueurSaventQuiCommenceAJouer()
    {
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.ChangePlayerTurn);
            PlayerTurnDto dto = frame.GetObjectFromMessage<PlayerTurnDto>();
            Check.That(dto.IdUserPlaying).IsStrictlyGreaterThan(0);
        }
    }
}
