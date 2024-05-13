using Application.Exceptions;
using Application.Exceptions.Game;
using Application.Interfaces;
using Application.Interfaces.Managers;

using CommonTests;
using CommonTests.Fixtures;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using Infrastructure.Services.Managers;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "ServerUpdate")]
public class ServerUpdateStepsDefinition : BaseStepsDefinition
{
    private long currentPlayerId;

    protected ServerUpdateStepsDefinition(ScenarioContext context) : base(context)
    {
        GetService<ITcpServer, TcpServerMock>().ThreadSleepActive = false;
        GetService<ISeedGenerator, SeedGeneratorMock>().Seed = 2002;
        RegisterHandlers();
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
            Check.ThatCode(() => client.GetMessageFrameByCommandType(FrameCommandType.LobbyTimerExpired)).DoesNotThrow();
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
        await Task.Delay(10000);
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
        Game game = GetService<IGameManager, GameManager>().GetById(GameId) ?? throw new GameNotFoundForPlayerException("Player isn't in a game");
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.ChangePlayerTurn);
            PlayerTurnDto dto = frame.GetObjectFromMessage<PlayerTurnDto>();
            currentPlayerId = dto.IdUserPlaying;
            Check.That(dto.IdUserPlaying).IsStrictlyGreaterThan(0);
            Check.That(currentPlayerId).IsEqualTo(game.PlayerPlaying.Id);
        }
    }

    [Then(@"Le client qui commence à jouer reçoit la liste des mouvements possibles")]
    public void ThenLeClientQuiCommenceAJouerRecoitLaListeDesMouvementsPossibles()
    {
        Game game = GetService<IGameManager, GameManager>().GetById(GameId) ?? throw new GameNotFoundForPlayerException("Player isn't in a game");
        foreach (ClientMock client in Clients)
        {
            if (client.User!.Id == currentPlayerId)
            {
                MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.PossibleMoves);
                PossibleMovesDto dto = frame.GetObjectFromMessage<PossibleMovesDto>();
                Check.That(dto.Moves.Count).IsStrictlyGreaterThan(0);
                Check.That(client.User!.Id).IsEqualTo(game.PlayerPlaying.Id);
            }
            else
            {
                Check.ThatCode(() => client.GetMessageFrameByCommandType(FrameCommandType.PossibleMoves)).Throws<MessageFrameNotFoundException>();
                Check.That(client.User!.Id).IsNotEqualTo(game.PlayerPlaying.Id);
            }
        }
    }

    [Then("Les clients reçoivent le nombre de domino de chaque joueurs")]
    public void ThenLesClientsRecoiventLeNombreDeDominoDeChaqueJoueurs()
    {
        foreach (ClientMock client in Clients)
        {
            MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.NumberOfDominoPerPlayer);
            NumberOfDominoPerPlayerDto dto = frame.GetObjectFromMessage<NumberOfDominoPerPlayerDto>();
            Check.That(dto.NumberOfDomino.Count).IsEqualTo(Clients.Count);
        }
    }
}
