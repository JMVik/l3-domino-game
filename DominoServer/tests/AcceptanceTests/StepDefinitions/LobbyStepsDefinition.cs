using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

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

        await SendRequest(new MessageFrame(FrameCommandType.CreationLobby, client.Id, new Guid(), dto.ToJson()), client);
    }

    [When("Le client (.*) envoie une requête pour rejoindre le lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourRejoindreLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        JoinLobbyDto dto = new()
        {
            LobbyIdToJoin = lobby!.Id,
        };

        await SendRequest(new MessageFrame(FrameCommandType.JoinLobby, client.Id, new Guid(), dto.ToJson()), client);
    }

    [When("Le client (.*) envoie une requête pour quitter le lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourQuitterLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        LeaveLobbyDto dto = new()
        {
            LobbyIdToLeave = lobby!.Id,
        };

        await SendRequest(new MessageFrame(FrameCommandType.LeaveLobby, client.Id, new Guid(), dto.ToJson()), client);
    }

    [When("Le client (.*) envoie une requête pour quitter le lobby (.*)")]
    public async Task WhenLeClientEnvoieUneRequetePourQuitterLeLobby(int clientId, int lobbyId)
    {
        ClientMock client = GetClientWithId(clientId);
        LeaveLobbyDto dto = new()
        {
            LobbyIdToLeave = lobbyId,
        };

        await SendRequest(new MessageFrame(FrameCommandType.LeaveLobby, client.Id, new Guid(), dto.ToJson()), client);
    }

    [When("Le client (.*) envoie une requête pour obtenir la liste des lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourObtenirLaListeDesLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        await SendRequest(new MessageFrame(FrameCommandType.GetAllLobbies, client.Id, new Guid(), string.Empty), client);
    }

    [When("Le client (.*) envoie une requête pour changer son état de préparation")]
    public async Task WhenLeClientEnvoieUneRequetePourChangerSonEtatDePreparation(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        ReadyStateChangeDto dto = new()
        {
            LobbyId = lobby!.Id,
        };
        await SendRequest(new MessageFrame(FrameCommandType.ReadyStateChange, client.Id, new Guid(), dto.ToJson()), client);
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
        Check.That(lobby!.Timer).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<int> dto = VerifyOkResultForClient<ResponseObjectDto<int>>(client);
            Check.That(dto.Object).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }
    
    [Then("Le timer envoyé aux clients est inchangé")]
    public void ThenLeTimerEnvoyeAuxClientsEstInchange()
    {
        Check.That(lobby!.Timer).Equals(ITimerManager.LobbyTimerAtLeastOneReady);
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<int> dto = VerifyOkResultForClient<ResponseObjectDto<int>>(client);
            Check.That(dto.Object).IsEqualTo(ITimerManager.LobbyTimerAtLeastOneReady);
        }
    }

    [Then("Le timer le plus court est envoyé aux clients")]
    public void ThenLeTimerLePlusCourtEstEnvoyeAuxClients()
    {
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<int> dto = VerifyOkResultForClient<ResponseObjectDto<int>>(client);
            Check.That(dto.Object).IsEqualTo(ITimerManager.LobbyTimerAllReady);
        }
    }

    [Then("Le timer annulé est envoyé aux clients")]
    public void ThenLeTimerAnnuleEstEnvoyeAuxClients()
    {
        foreach (ClientMock client in Clients)
        {
            ResponseObjectDto<int> dto = VerifyOkResultForClient<ResponseObjectDto<int>>(client);
            Check.That(dto.Object).IsEqualTo(ITimerManager.LobbyTimerCanceled);
        }
    }
}
