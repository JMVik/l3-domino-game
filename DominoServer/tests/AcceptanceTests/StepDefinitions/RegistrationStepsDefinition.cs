using Application.Commands;
using Application.Exceptions;

using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Registration")]
public class RegistrationStepsDefinition : BaseStepsDefinition
{
    private string? userEmail;
    private Exception? exception;

    public RegistrationStepsDefinition(ScenarioContext context) : base(context)
    {
    }

    [Given("Un client qui veut s'inscrire")]
    public void GivenUnClientQuiVeutSinscrire()
    {
        // Nothing
    }

    [Given(@"Un client déjà inscrit avec l'email ""([^""]*)""")]
    public async Task GivenUnClientDejaInscritAvecLemail(string email)
    {
        await DbContext.Users.AddAsync(new UserEntity
        {
            Email = email,
            Login = "login",
            Password = "password"
        });
        await DbContext.SaveChangesAsync();
    }

    [When(@"Le client demande à s inscrire avec l email ""([^""]*)"", le login ""([^""]*)"" et le mdp ""([^""]*)""")]
    public async Task WhenLeClientDemandeAsInscrireAvecLEmailLeLoginEtLeMdp(string email, string login, string password)
    {
        userEmail = email;
        CreateUserCommand command = new()
        {
            Email = email,
            Login = login,
            Password = password
        };
        try
        {
            await Dispatcher.Dispatch(command);
        }
        catch (Exception ex)
        {
            exception = ex;
        }
    }

    [Then("Le client est inscrit")]
    public async Task ThenLeClientEstInscrit()
    {
        Check.That(await DbContext.Users.AnyAsync(u => u.Email.Equals(userEmail))).IsTrue();
    }

    [Then(@"Le client n'est pas inscrit")]
    public void ThenLeClientNestPasInscrit()
    {
        Check.That(exception).IsNotNull();
        Check.That(exception).IsInstanceOf<UserAlreadyExistException>();
    }
}
