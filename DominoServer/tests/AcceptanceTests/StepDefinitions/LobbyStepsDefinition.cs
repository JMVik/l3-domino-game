using Application.Interfaces.Managers;
using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

using Timer = DominoCommon.com.domino.common.Scripts.Domain.Timer;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Lobby")]
public class LobbyStepsDefinition : BaseStepsDefinition
{
    protected LobbyStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given("Le client (.*) a déjà un lobby")]
    public void GivenLeClientADejaUnLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().CreateLobby(client, 4);
        Lobby = GetService<ILobbyManager>().GetLobbyForClient(client);
        Check.That(Lobby).IsNotNull();
    }

    [Given("Le lobby est complet")]
    public void GivenLeLobbyEstComplet()
    {
        Lobby!.MaxNumberOfPlayer = 1;
    }

    [When("Le client (.*) envoie une requête pour créer un lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourCreerUnLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        CreateLobbyDto dto = new()
        {
            MaxNumberOfPlayer = 4
        };

        await SendRequest(MessageFrameHelper.CreateLobbyFrame(dto), client);
    }

    [When("Le client (.*) envoie une requête pour rejoindre le lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourRejoindreLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        JoinLobbyDto dto = new()
        {
            LobbyIdToJoin = Lobby!.Id,
        };

        await SendRequest(MessageFrameHelper.JoinLobbyFrame(dto), client);
    }

    [When("Le client (.*) envoie une requête pour quitter le lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourQuitterLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        await SendRequest(MessageFrameHelper.LeaveLobbyFrame(), client);
    }

    [When("Le client (.*) envoie une requête pour obtenir la liste des lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourObtenirLaListeDesLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        await SendRequest(MessageFrameHelper.GetAllLobbyFrame(), client);
    }

    [When("Le client (.*) envoie une requête pour changer son état de préparation")]
    public async Task WhenLeClientEnvoieUneRequetePourChangerSonEtatDePreparation(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        await SendRequest(MessageFrameHelper.ReadyLobbyFrame(), client);
    }

    [Then("Le client (.*) rejoint le lobby")]
    public void ThenLeClientRejointLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().PlayerIsAlreadyInALobby(client)).IsTrue();
    }

    [Then("Un nouveau lobby pour le client (.*) est créé")]
    public void ThenUnNouveauLobbyPourLeClientEstCree(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().GetLobbyForClient(client)).IsNotNull();
    }

    [Then("Le client (.*) quitte le lobby")]
    public void ThenLeClientQuitteLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().GetLobbyForClient(client)).IsNull();
    }

    [Then("Le lobby est supprimé")]
    public void ThenLeLobbyEstSupprime()
    {
        Check.That(GetService<ILobbyManager>().GetLobbyById(Lobby!.Id)).IsNull();
    }

    [Then("La liste des lobby est retourné au client (.*)")]
    public void ThenLaListeDesLobbyEstRetourneAuClient(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        ResponseObjectDto<LobbiesDto> dto = VerifyOkResultForClient<ResponseObjectDto<LobbiesDto>>(client);
        Check.That(dto.Object.Lobbies.Count).IsStrictlyGreaterThan(0);
    }

    [Then("La liste vide des lobby est retourné au client (.*)")]
    public void ThenLaListeVideDesLobbyEstRetourneAuClient(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        ResponseObjectDto<LobbiesDto> dto = VerifyOkResultForClient<ResponseObjectDto<LobbiesDto>>(client);
        Check.That(dto.Object.Lobbies.Count).IsEqualTo(0);
    }

    [Then("Un timer est envoyé aux clients")]
    public void ThenUnTimerEstEnvoyeAuxClients()
    {
        Check.That(Lobby!.Timer.Duration).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        Check.That(Lobby!.Timer.HasStarted).IsTrue();
        foreach (ClientMock client in Clients)
        {
            Check.That(client.FrameSended!.CommandType).IsEqualTo(FrameCommandType.LobbyTimerUpdated);
            TimerDto dto = client.FrameSended!.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }
    
    [Then("Le timer envoyé aux clients est inchangé")]
    public void ThenLeTimerEnvoyeAuxClientsEstInchange()
    {
        Check.That(Lobby!.Timer.Duration).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        Check.That(Lobby!.Timer.HasStarted).IsTrue();
        foreach (ClientMock client in Clients)
        {
            Check.That(client.FrameSended!.CommandType).IsEqualTo(FrameCommandType.LobbyTimerUpdated);
            TimerDto dto = client.FrameSended!.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }

    [Then("Le timer le plus court est envoyé aux clients")]
    public void ThenLeTimerLePlusCourtEstEnvoyeAuxClients()
    {
        foreach (ClientMock client in Clients)
        {
            Check.That(client.FrameSended!.CommandType).IsEqualTo(FrameCommandType.LobbyTimerUpdated);
            TimerDto dto = client.FrameSended!.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(ITimerManager.LobbyTimerAllReady);
        }
    }

    [Then("Le timer annulé est envoyé aux clients")]
    public void ThenLeTimerAnnuleEstEnvoyeAuxClients()
    {
        Check.That(Lobby!.Timer.HasStarted).IsFalse();
        foreach (ClientMock client in Clients)
        {
            Check.That(client.FrameSended!.CommandType).IsEqualTo(FrameCommandType.LobbyTimerUpdated);
            TimerDto dto = client.FrameSended!.GetObjectFromMessage<TimerDto>();
            Check.That(dto.Duration).IsEqualTo(ITimerManager.LobbyTimerCanceled);
        }
    }
}
