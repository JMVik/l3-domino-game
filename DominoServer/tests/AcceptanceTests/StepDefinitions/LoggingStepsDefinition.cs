using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using Infrastructure.Database.Entities;

using SpecFlow.Internal.Json;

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
    public void GivenUnClientInscritAvecLemailLeLoginEtLeMdp(string emailClient, string loginClient, string passwordClient)
    {
        email = emailClient;
        login = loginClient;
        password = passwordClient;
        DbContext.Users.Add(new UserEntity
        {
            Login = login,
            Email = email,
            Password = password
        });
        DbContext.SaveChanges();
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

        await SendRequest(new MessageFrame(FrameCommandType.Connexion, dto.ToJson()), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se connecter avec un login inconnu")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnLoginInconnu(int cliendId)
    {
        LoggingDto dto = new()
        {
            Login = string.Empty,
            Password = password!
        };

        await SendRequest(new MessageFrame(FrameCommandType.Connexion, dto.ToJson()), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se connecter avec un mauvais mot de passe")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnMauvaisMotDePasse(int cliendId)
    {
        LoggingDto dto = new()
        {
            Login = login!,
            Password = string.Empty
        };

        await SendRequest(new MessageFrame(FrameCommandType.Connexion, dto.ToJson()), GetClientWithId(cliendId));
    }

    [When("Le client (.*) demande à se déconnecter")]
    public async Task WhenLeClientDemandeASeDeconnecter(int cliendId)
    {
        await SendRequest(new MessageFrame(FrameCommandType.Deconnexion, string.Empty), GetClientWithId(cliendId));
    }

    [Then("Le client (.*) reçoit son token et son id")]
    public void ThenLeClientRecoitSonTokenEtSonId(int clientId)
    {
        ResponseObjectDto<TokenAndIdDto> dto = VerifyOkResultForClient<ResponseObjectDto<TokenAndIdDto>>(GetClientWithId(clientId));
        Check.That(dto.Object.Token).IsNotEmpty();
        Check.That(dto.Object.UserId).IsNotEqualTo(DbContext.Users.First(u => u.Login.Equals(login)).Id);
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
}