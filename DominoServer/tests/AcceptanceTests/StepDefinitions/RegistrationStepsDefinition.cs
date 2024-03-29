using DominoCommon.com.domino.common.Scripts.ExtensionMethods;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using Infrastructure.Database.Entities;

using Microsoft.EntityFrameworkCore;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "Registration")]
public class RegistrationStepsDefinition : BaseStepsDefinition
{
    private string? userEmail;

    public RegistrationStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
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

    [When(@"Le client (.*) demande à s inscrire avec l email ""([^""]*)"", le login ""([^""]*)"" et le mdp ""([^""]*)""")]
    public async Task WhenLeClientDemandeAsInscrireAvecLEmailLeLoginEtLeMdp(int clientId, string email, string login, string password)
    {
        userEmail = email;
        RegistrationDto dto = new()
        {
            Email = email,
            Login = login,
            Password = password
        };
        await SendRequest(new MessageFrame(FrameCommandType.Registration, dto.ToJson()), GetClientWithId(clientId));
    }

    [Then("Le client (.*) reçoit une confirmation")]
    public void ThenLeClientRecoitUneConfirmation(int clientId)
    {
        VerifyOkResultForClient<ResponseDto>(GetClientWithId(clientId));
    }

    [Then("Le client est inscrit")]
    public async Task ThenLeClientEstInscrit()
    {
        Check.That(await DbContext.Users.AnyAsync(u => u.Email.Equals(userEmail))).IsTrue();
    }

    [Then("Le client (.*) reçoit une erreur")]
    public void ThenLeClientRecoitUneErreur(int clientId)
    {
        VerifyBadResultForClient(GetClientWithId(clientId));
    }
}
