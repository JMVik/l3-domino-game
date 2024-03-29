using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;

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
        GetService<ILobbyManager>().CreateLobby(PlayerForClient(client), 4);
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
        GetService<ILobbyManager>().AddPlayerToLobby(PlayerForClient(client), lobby!.Id);
    }

    [When("Le client (.*) envoie une requête pour créer un lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourCreerUnLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        CreateLobbyDto dto = new()
        {
            Creator = PlayerForClient(client)
        };

        await SendRequest(new MessageFrame(FrameCommandType.CreationLobby, client.Id, new Guid(), dto.ToJson()), client);
    }

    [When("Le client (.*) envoie une requête pour rejoindre le lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourRejoindreLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        JoinLobbyDto dto = new()
        {
            JoiningPlayer = PlayerForClient(client),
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
            LeavingPlayer = PlayerForClient(client),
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
            LeavingPlayer = PlayerForClient(client),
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

    [Then("Le client (.*) rejoint le lobby")]
    public void ThenLeClientRejointLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().PlayerIsAlreadyInALobby(PlayerForClient(client))).IsTrue();
        VerifyOkResultForClient<ResponseDto>(client);
    }

    [Then("Une erreur de création de lobby est envoyée au client (.*)")]
    public void ThenUneErreurDeCreationDeLobbyEstEnvoyeeAuClient(int clientId)
    {
        VerifyBadResultForClient(GetClientWithId(clientId));
    }

    [Then("Une erreur de rejoignement est envoyée au client (.*)")]
    public void ThenUneErreurDeRejoignementEstEnvoyeeAuClient(int clientId)
    {
        VerifyBadResultForClient(GetClientWithId(clientId));
    }

    [Then("Un nouveau lobby pour le client (.*) est créé")]
    public void ThenUnNouveauLobbyPourLeClientEstCree(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().GetLobbyForClient(client)).IsNotNull();
        VerifyOkResultForClient<ResponseDto>(client);
    }

    [Then("Le client (.*) quitte le lobby")]
    public void ThenLeClientQuitteLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().GetLobbyForClient(client)).IsNull();
        VerifyOkResultForClient<ResponseDto>(client);
    }

    [Then("Le lobby est supprimé")]
    public void ThenLeLobbyEstSupprime()
    {
        Check.That(GetService<ILobbyManager>().GetLobbyById(lobby!.Id)).IsNull();
    }

    [Then("Une erreur de départ du lobby est envoyée au client (.*)")]
    public void ThenUneErreurDeDepartDuLobbyEstEnvoyeeAuClient(int clientId)
    {
        VerifyBadResultForClient(GetClientWithId(clientId));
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

    [Then("Le client (.*) reçoit une confirmation")]
    public void ThenLeClientRecoitUneConfirmation(int clientId)
    {
        VerifyOkResultForClient<ResponseDto>(GetClientWithId(clientId));
    }

    private static LobbyPlayer PlayerForClient(IClient client) => new()
    {
        Id = client.Id,
        Login = "NiceClient"
    };
}
