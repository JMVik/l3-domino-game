using Application.Exceptions;
using Application.Interfaces;
using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using Infrastructure.Services;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Lobby")]
public class LobbyStepsDefinition : BaseStepsDefinition
{
    private ClientMock clientMock = new()
    {
        Id = 55
    };

    private Exception? exception;

    protected LobbyStepsDefinition(ScenarioContext context) : base(context)
    {
        GetService<MessageFrameHandlers>().RegisterHandlers();
    }

    [When("Un client envoie une requête pour créer un lobby")]
    public async Task WhenUnClientEnvoieUneRequetePourCreerUnLobby()
    {
        CreateLobbyDto dto = new CreateLobbyDto()
        {
            Creator = new LobbyPlayer()
            {
                Id = clientMock.Id,
                Login = string.Empty
            },
        };
        try
        {
            await SendRequest(new MessageFrame(FrameCommandType.CreationLobby, clientMock.Id, new Guid(), dto.ToBase64()), clientMock);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [Then("Un nouveau lobby est créé")]
    public void ThenUnNouveauLobbyEstCree()
    {
        Lobby? lobby = GetService<ILobbyManager>().GetLobbyForClient(clientMock);
        Check.That(lobby).IsNotNull();
        Check.That(lobby!.Creator.Id).IsEqualTo(55);
    }

    [Given(@"Le client a déjà un lobby")]
    public void GivenLeClientADejaUnLobby()
    {
        var creator = new LobbyPlayer()
        {
            Id = clientMock.Id,
            Login = string.Empty
        };
        GetService<ILobbyManager>().CreateLobby(creator, 4);
        Lobby? lobby = GetService<ILobbyManager>().GetLobbyForClient(clientMock);
        Check.That(lobby).IsNotNull();
    }

    [Then(@"Une erreur de création de lobby est envoyée au client")]
    public void ThenUneErreurDeCreationDeLobbyEstEnvoyeeAuClient()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsInstanceOf<UserAlreadyCreatedALobbyException>();
    }
}
