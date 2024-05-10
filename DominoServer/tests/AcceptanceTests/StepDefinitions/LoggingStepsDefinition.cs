using Application.Interfaces.Managers;
using Application.Interfaces.Repositories;

using CommonTests.Fixtures;

using Domain;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Logging")]
public class LoggingStepsDefinition : BaseStepsDefinition
{
    private string? email;
    private string? login;
    private string? password;

    protected LoggingStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [Given(@"Un client inscrit avec l'email ""([^""]*)"", le login ""([^""]*)"" et le mdp ""([^""]*)""")]
    public async Task GivenUnClientInscritAvecLemailLeLoginEtLeMdp(string emailClient, string loginClient, string passwordClient)
    {
        email = emailClient;
        login = loginClient;
        password = passwordClient;
        await GetService<IUserRepository>().Create(new User(email, login), password);
    }

    [Given("Le client (.*) est logged in")]
    public void GivenLeClientEstLoggedIn(int cliendId)
    {
        ClientMock client = GetClientWithId(cliendId);
        client.IsLoggedIn = true;
        client.User = DbContext.Users.First(u => u.Login.Equals(login)).ToDomainEntity();
    }

    [Given("Le client (.*) n'est pas logged in")]
    public void GivenLeClientNestPasLoggedIn(int clientId)
    {
        Check.That(GetClientWithId(clientId).IsLoggedIn).IsFalse();
    }

    [When("Le client (.*) demande à se connecter avec les bons identifiants")]
    public async Task WhenLeClientDemandeASeConnecterAvecLesBonsIdentifiants(int cliendId)
    {
        LoggingDto dto = new()
        {
            Login = login!,
            Password = password!
        };

        await SendRequest(MessageFrameBuilder.ConnectionFrame(dto), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se connecter avec un login inconnu")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnLoginInconnu(int cliendId)
    {
        LoggingDto dto = new()
        {
            Login = string.Empty,
            Password = password!
        };

        await SendRequest(MessageFrameBuilder.ConnectionFrame(dto), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se connecter avec un mauvais mot de passe")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnMauvaisMotDePasse(int cliendId)
    {
        LoggingDto dto = new()
        {
            Login = login!,
            Password = string.Empty
        };

        await SendRequest(MessageFrameBuilder.ConnectionFrame(dto), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se déconnecter")]
    public async Task WhenLeClientDemandeASeDeconnecter(int cliendId)
    {
        await SendRequest(MessageFrameBuilder.DisconnectionFrame(), GetClientWithId(cliendId));
    }
    
    [Then("Le client (.*) reçoit son token et son utilisateur")]
    public void ThenLeClientRecoitSonTokenEtSonUtilisateur(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        ResponseObjectDto<ConnectionResponseDto> dto = VerifyOkResultForClient<ResponseObjectDto<ConnectionResponseDto>>(client);
        Check.That(dto.Object.Token).IsNotEmpty();
        Check.That(dto.Object.User).IsNotNull();
        Check.That(dto.Object.User.Login).IsEqualTo(client.User!.Login);
    }

    [Then("Le client (.*) est connecté")]
    public void ThenLeClientEstConnecte(int cliendId)
    {
        ClientMock client = GetClientWithId(cliendId);
        Check.That(client.IsLoggedIn).IsTrue();
        Check.That(client.User).IsNotNull();
    }

    [Then("Le client (.*) est déconnecté")]
    public void ThenLeClientEstDeconnecte(int cliendId)
    {
        ClientMock client = GetClientWithId(cliendId);
        Check.That(client.IsLoggedIn).IsFalse();
        Check.That(client.User).IsNull();
    }

    [Then("Le client (.*) n'est plus dans aucun lobby")]
    public void ThenLeClientNestPlusDansAucunLobby(int clientId)
    {
        Check.That(GetService<ILobbyManager>().GetLobbyForClient(GetClientWithId(clientId))).IsNull();
    }

    [Then("Le client (.*) est bien déconnecté de tous les chats")]
    public void ThenLeClientEstBienDeconnecteDeTousLesChats(int clientId)
    {
        Check.That(GetService<IChatManager>().GetChatsForClient(GetClientWithId(clientId))).CountIs(0);
    }
}