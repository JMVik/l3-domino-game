using Application.Commands.User;
using Application.Exceptions;

using Infrastructure.Database.Entities;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Logging")]
public class LoggingStepsDefinition : BaseStepsDefinition
{
    private string? email;
    private string? login;
    private string? password;
    private Exception? exception;

    protected LoggingStepsDefinition(ScenarioContext context) : base(context)
    {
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

    [Given("Le client est logged in")]
    public void GivenLeClientEstLoggedIn()
    {
        Clients[0].IsLoggedIn = true;
    }

    [Given("Le client n'est pas logged in")]
    public void GivenLeClientNestPasLoggedIn()
    {
        Check.That(Clients[0].IsLoggedIn).IsFalse();
    }

    [When("Le client demande à se connecter avec les bons identifiants")]
    public async Task WhenLeClientDemandeASeConnecterAvecLesBonsIdentifiants()
    {
        LoginUserCommand cmd = new()
        {
            Login = login!,
            Password = password!,
            Client = Clients[0]
        };
        await Dispatcher.Dispatch(cmd);
    }

    [When("Le client demande à se connecter avec un login inconnu")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnLoginInconnu()
    {
        LoginUserCommand cmd = new()
        {
            Login = string.Empty,
            Password = password!,
            Client = Clients[0]
        };

        try
        {
            await Dispatcher.Dispatch(cmd);
        } 
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [When("Le client demande à se connecter avec un mauvais mot de passe")]
    public async Task WhenLeClientDemandeASeConnecterAvecUnMauvaisMotDePasse()
    {
        LoginUserCommand cmd = new()
        {
            Login = login!,
            Password = string.Empty,
            Client = Clients[0]
        };

        try
        {
            await Dispatcher.Dispatch(cmd);
        } 
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [When("Le client demande à se déconnecter")]
    public async Task WhenLeClientDemandeASeDeconnecter()
    {
        LogoutUserCommand cmd = new()
        {
            Client = Clients[0]
        };

        try
        {
            await Dispatcher.Dispatch(cmd);
        } catch (Exception ex)
        {
            exception = ex;
        }
    }


    [Then("Le client est connecté")]
    public void ThenLeClientEstConnecte()
    {
        Check.That(Clients[0].IsLoggedIn).IsTrue();
        Check.That(Clients[0].User).IsNotNull();
    }

    [Then("Le client reçoit une erreur")]
    public void ThenLeClientRecoitUneErreur()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsAnInstanceOfOneOf([typeof(UserNotExistingException), typeof(WrongPasswordException), typeof(ClientAlreadyLogoutException)]);
    }

    [Then("Le client est déconnecté")]
    public void ThenLeClientEstDeconnecte()
    {
        Check.That(Clients[0].IsLoggedIn).IsFalse();
        Check.That(Clients[0].User).IsNull();
    }
}