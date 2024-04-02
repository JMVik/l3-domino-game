using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using Timer = DominoCommon.com.domino.common.Scripts.Timer;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Lobby")]
public class LobbyStepsDefinition : BaseStepsDefinition
{
    private Lobby? lobby;

    protected LobbyStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given("Le client (.*) a déjà un lobby")]
    public void GivenLeClientADejaUnLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().CreateLobby(client, 4);
        lobby = GetService<ILobbyManager>().GetLobbyForClient(client);
        Check.That(lobby).IsNotNull();
    }

    [Given("Le client (.*) a déjà un lobby avec (.*) places")]
    public void GivenLeClientADejaUnLobbyAvecPlaces(int clientId, int maxNumberOfPlayers)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().CreateLobby(client, maxNumberOfPlayers);
        lobby = GetService<ILobbyManager>().GetLobbyForClient(client);
        Check.That(lobby).IsNotNull();
    }

    [Given("Le lobby est complet")]
    public void GivenLeLobbyEstComplet()
    {
        lobby!.MaxNumberOfPlayer = 1;
    }

    [Given("Le client (.*) a rejoint le lobby")]
    public void GivenLeClientARejointLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().AddPlayerToLobby(client, lobby!.Id);
    }
    
    [Given("Le client (.*) est déjà prêt")]
    public void GivenLeClientEstDejaPret(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        GetService<ILobbyManager>().ReadyPlayerStateChange(client, lobby!.Id);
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
            LobbyIdToJoin = lobby!.Id,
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
        Check.That(GetService<ILobbyManager>().GetLobbyById(lobby!.Id)).IsNull();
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
        Check.That(lobby!.Timer.Duration).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        Check.That(lobby!.Timer.HasStarted).IsTrue();
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<Timer> dto = VerifyOkResultForClient<ResponseObjectDto<Timer>>(client);
            Check.That(dto.Object.Duration).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }
    
    [Then("Le timer envoyé aux clients est inchangé")]
    public void ThenLeTimerEnvoyeAuxClientsEstInchange()
    {
        Check.That(lobby!.Timer.Duration).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        Check.That(lobby!.Timer.HasStarted).IsTrue();
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<Timer> dto = VerifyOkResultForClient<ResponseObjectDto<Timer>>(client);
            Check.That(dto.Object.Duration).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }

    [Then("Le timer le plus court est envoyé aux clients")]
    public void ThenLeTimerLePlusCourtEstEnvoyeAuxClients()
    {
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<Timer> dto = VerifyOkResultForClient<ResponseObjectDto<Timer>>(client);
            Check.That(dto.Object.Duration).IsEqualTo(ITimerManager.LobbyTimerAllReady);
        }
    }

    [Then("Le timer annulé est envoyé aux clients")]
    public void ThenLeTimerAnnuleEstEnvoyeAuxClients()
    {
        Check.That(lobby!.Timer.HasStarted).IsFalse();
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<Timer> dto = VerifyOkResultForClient<ResponseObjectDto<Timer>>(client);
            Check.That(dto.Object.Duration).IsEqualTo(ITimerManager.LobbyTimerCanceled);
        }
    }
}
