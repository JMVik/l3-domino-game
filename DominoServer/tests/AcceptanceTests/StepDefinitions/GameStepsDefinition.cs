using Application.Exceptions;
using Application.Interfaces.Managers;

using CommonTests.Fixtures;
using Domain.Game;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using Infrastructure.Services.Managers;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Game")]
public class GameStepsDefinition : BaseStepsDefinition
{
    protected GameStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given(@"La partie a débuté")]
    public void GivenLaPartieADebute()
    {
        Game game = GetService<IGameManager, GameManager>().GetById(GameId);
        game.DistributeDominoes();
        game.StartTimer.HasStarted = false;
        game.PlaceFirstDomino();
    }

    [When("Le client (.*) se met prêt dans la game")]
    public async Task WhenLeClientSeMetPretDansLaGame(int clientId)
    {
        await SendRequest(MessageFrameBuilder.ReadyInGameFrame(), GetClientWithId(clientId));
    }

    [When(@"Le client place un domino")]
    public async Task WhenLeClientPlaceUnDomino()
    {
        Game game = GetService<IGameManager, GameManager>().GetById(GameId) ?? throw new GameNotFoundForPlayerException("Player isn't in a game");

        PlayerPlayDto dto = new()
        {
            IdUserPlayed = game.LastGameMove.PlayerId,
            PlayActionType = PlayActionType.PlaceDomino,
            Moves = new MoveDto
            {
                Domino = new DominoDto
                {
                    Side1 = game.LastGameMove.Domino.Side1,
                    Side2 = game.LastGameMove.Domino.Side2
                },
                Col = game.LastGameMove.Col,
                Row = game.LastGameMove.Row,
                Orientation = game.LastGameMove.Orientation,
                PlayerId = game.LastGameMove.PlayerId
            }
        };

        foreach (ClientMock client in Clients)
        {
            if (game.PlayerPlaying.Id == client.User!.Id)
            {
                await SendRequest(MessageFrameBuilder.PlayerPlaysFrame(dto), client);
            }
        }
        await WaitOneCycle();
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

    [Then(@"Le domino est placé et les autres joueurs reçoivent l'information")]
    public void ThenLeDominoEstPlaceEtLesAutresJoueursRecoiventLinformation()
    {
        Game game = GetService<IGameManager, GameManager>().GetById(GameId) ?? throw new GameNotFoundForPlayerException("Player isn't in a game");
        foreach (ClientMock client in Clients)
        {
            if (client.User!.Id == game.LastGameMove.PlayerId)
            {
                GamePlayer player = game.Players.First(p => p.Id == client.User!.Id);
                MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.PlayerPlays);
                PlayerPlayDto dto = frame.GetObjectFromMessage<PlayerPlayDto>();
                Check.That(dto.PlayActionType).IsEqualTo(PlayActionType.PlaceDomino);
                Check.That(dto.IdUserPlayed).IsStrictlyGreaterThan(0);
                Check.That(player.Hand.Count).IsStrictlyLessThan(7);
            }
            else
            {
                MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.PlayerPlays);
                PlayerPlayDto dto = frame.GetObjectFromMessage<PlayerPlayDto>();
                Check.That(dto.PlayActionType).IsEqualTo(PlayActionType.PlaceDomino);
                Check.That(dto.IdUserPlayed).IsNotEqualTo(client.User!.Id);
            }
        }
    }
}