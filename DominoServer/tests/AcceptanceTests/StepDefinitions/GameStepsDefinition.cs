using Application.Interfaces.Managers;

using CommonTests.Fixtures;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Game")]
public class GameStepsDefinition : BaseStepsDefinition
{
    private static int gameIdCounter = 1;
    private int gameId;

    protected GameStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given("Il existe une game avec le client (.*) et (.*) pour (.*) joueurs")]
    public void GivenIlExisteUneGameAvecLeClientEt(int clientId1, int clientId2, int numberOfPlayer)
    {
        gameId = gameIdCounter++;
        LobbyPlayer player1 = new(GetClientWithId(clientId1).User!);
        GetService<IGameManager>().CreateGameFromLobby(new Lobby(gameId, player1, numberOfPlayer)
        {
            PlayersInLobby = [player1, new LobbyPlayer(GetClientWithId(clientId2).User!)]
        });
    }

    [Given("Le client (.*) est déjà prêt dans la game")]
    public void GivenLeClientEstDejaPretDansLaGame(int clientId)
    {
        ClientMock mock = GetClientWithId(clientId);
        GetService<IGameManager>().GetForClient(mock)!.Players.First(gp => gp.Id == mock.User!.Id).IsReady = true;
    }

    [When("Le client (.*) se met prêt dans la game")]
    public async Task WhenLeClientSeMetPretDansLaGame(int clientId)
    {
        await SendRequest(MessageFrameHelper.ReadyInGameFrame(), GetClientWithId(clientId));
    }

    [Then("Le client (.*) est prêt dans la game")]
    public void ThenLeClientEstPretDansLaGame(int clientId)
    {
        ClientMock mock = GetClientWithId(clientId);
        Check.That(GetService<IGameManager>().GetById(gameId).Players.First(gp => gp.Id == mock.User!.Id).IsReady).IsTrue();
    }

    [Then("Un timer est envoyé aux clients pour indiquer que la game commence")]
    public void ThenUnTimerEstEnvoyeAuxClientsPourIndiquerQueLaGameCommence()
    {
        foreach (ClientMock client in Clients)
        {
            Check.That(client.LastFrameSended!.CommandType).IsEqualTo(FrameCommandType.GameStarting);
            TimerDto dto = client.LastFrameSended!.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(IGameManager.GameTimerStarting);
        }
    }
}