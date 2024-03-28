using Application.Exceptions;
using Application.Interfaces;

using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using Infrastructure.Services;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Lobby")]
public class LobbyStepsDefinition : BaseStepsDefinition
{
    private readonly List<ClientMock> clients = [];

    private Exception? exception;
    private Lobby? lobby;

    protected LobbyStepsDefinition(ScenarioContext context) : base(context)
    {
        GetService<MessageFrameHandlers>().RegisterHandlers();
    }

    [Given("Un client d'id (.*)")]
    public void GivenUnClientDid(int clientId)
    {
        clients.Add(new ClientMock(clientId));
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

        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.CreationLobby, client.Id, new Guid(), dto.ToJson()), client);
        } 
        catch (Exception ex)
        {
            exception = ex;
        }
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

        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.JoinLobby, client.Id, new Guid(), dto.ToJson()), client);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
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

        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.LeaveLobby, client.Id, new Guid(), dto.ToJson()), client);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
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

        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.LeaveLobby, client.Id, new Guid(), dto.ToJson()), client);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [When("Le client (.*) envoie une requête pour obtenir la liste des lobby")]
    public async Task WhenLeClientEnvoieUneRequetePourObtenirLaListeDesLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.GetAllLobbies, client.Id, new Guid(), string.Empty), client);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [Then("Le client (.*) rejoint le lobby")]
    public void ThenLeClientRejointLeLobby(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(GetService<ILobbyManager>().PlayerIsAlreadyInALobby(PlayerForClient(client))).IsTrue();
    }

    [Then("Une erreur de création de lobby est envoyée au client")]
    public void ThenUneErreurDeCreationDeLobbyEstEnvoyeeAuClient()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsInstanceOf<UserAlreadyCreatedALobbyException>();
    }

    [Then("Une erreur de rejoignement est envoyée au client")]
    public void ThenUneErreurDeRejoignementEstEnvoyeeAuClient()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsAnInstanceOfOneOf([typeof(PlayerAlreadyInALobbyException), typeof(MaxNumberOfPlayerReachedException)]);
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

    [Then("Une erreur de départ du lobby est envoyée au client")]
    public void ThenUneErreurDeDepartDuLobbyEstEnvoyeeAuClient()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsAnInstanceOfOneOf([typeof(PlayerNotInALobbyException), typeof(LobbyNotExistingException)]);
    }

    [Then("La liste des lobby est retourné au client (.*)")]
    public void ThenLaListeDesLobbyEstRetourneAuClient(int clientId)
    {
        Check.That(exception).IsNull();
        ClientMock client = GetClientWithId(clientId);
        LobbiesDto dto = client.FrameSended!.Message.FromJsonToObject<LobbiesDto>();
        Check.That(dto.Lobbies.Count).IsStrictlyGreaterThan(0);
    }

    [Then("La liste vide des lobby est retourné au client (.*)")]
    public void ThenLaListeVideDesLobbyEstRetourneAuClient(int clientId)
    {
        Check.That(exception).IsNull();
        ClientMock client = GetClientWithId(clientId);
        LobbiesDto dto = client.FrameSended!.Message.FromJsonToObject<LobbiesDto>();
        Check.That(dto.Lobbies.Count).IsEqualTo(0);
    }

    private static LobbyPlayer PlayerForClient(IClient client) => new()
    {
        Id = client.Id,
        Login = "NiceClient"
    };

    private ClientMock GetClientWithId(int id) => clients.First(c => c.Id == id);
}
