using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using Infrastructure.Database.Entities;
using Infrastructure.Services;

using Microsoft.EntityFrameworkCore;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "InfoProfile")]
public class InfoProfileStepsDefinition : BaseStepsDefinition
{
    private string newPseudo;
    private string newBirthdate;
    private string newNationality;

    private const string startTime = "20/05/2024 20:04:36";
    private const string endTime = "20/05/2024 20:12:36";

    protected InfoProfileStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
        DbContext.Nationalities.Add(new NationalityEntity()
        {
            Name = "Australia"
        });
        DbContext.SaveChanges();
    }

    [When("Le client (.*) demande à accéder à ses informations")]
    public async Task WhenLeClientDemandeAAccederASesInformations(int clientId)
    {
        await SendRequest(MessageFrameBuilder.GetInfoProfileFrame(), GetClientWithId(clientId));
    }

    [When(@"Le client (.*) demande à modifier ses informations")]
    public async Task WhenLeClientDemandeAModifierSesInformations(int clientId)
    {
        UpdateProfileDto dto = new()
        {
            Login = newPseudo,
            Birthdate = newBirthdate,
            Nationality = newNationality
        };
        await SendRequest(MessageFrameBuilder.UpdateProfileFrame(dto), GetClientWithId(clientId));
    }

    [When(@"Le client (.*) demande à modifier ses informations avec le login ""([^""]*)"", la date de naissance ""([^""]*)"" et la nationalité ""([^""]*)""")]
    public async Task WhenLeClientDemandeAModifierSesInformationsAvecLeLoginLaDateDeNaissanceEtLaNationalite(int clientId, string login, string birthdate, string nationality)
    {
        newPseudo = login;
        newBirthdate = birthdate;
        newNationality = nationality;
        UpdateProfileDto dto = new()
        {
            Login = login,
            Birthdate = birthdate,
            Nationality = nationality
        };
        await SendRequest(MessageFrameBuilder.UpdateProfileFrame(dto), GetClientWithId(clientId));
    }

    [When(@"Le client (.*) demande à modifier son mot de passe ""([^""]*)"" par ""([^""]*)""")]
    public async Task WhenLeClientDemandeAModifierSonMotDePassePar(int clientId, string actualPassword, string newPassword)
    {
        PasswordChangeDto dto = new()
        {
            ActualPassword = actualPassword,
            NewPassword = newPassword
        };
        await SendRequest(MessageFrameBuilder.UpdatePasswordFrame(dto), GetClientWithId(clientId));
    }

    [When(@"Le client (.*) demande à accéder aux informations du client ""([^""]*)""")]
    public async Task WhenLeClientDemandeAAccederAuxInformationsDuClient(int clientId1, string login2)
    {
        GetOtherUserInfoDto dto = new()
        {
            Login = login2
        };
        await SendRequest(MessageFrameBuilder.GetOtherUserInfoFrame(dto), GetClientWithId(clientId1));
    }

    [Then("Le client (.*) reçoit bien ses informations")]
    public void ThenLeClientRecoitBienSesInformations(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.Response);
        Check.That(frame.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(frame.SubCommandType).IsEqualTo(FrameCommandType.GetInfoProfile);

        ResponseObjectDto<InfoProfileDto> dto = VerifyOkResultForClient<ResponseObjectDto<InfoProfileDto>>(client);
        Check.That(dto.Object.User.Email).IsEqualTo(client.User!.Email);
        Check.That(dto.Object.User.Login).IsEqualTo(client.User!.Login);
        Check.That(dto.Object.User.Score).IsEqualTo(client.User!.Score);
        Check.That(dto.Object.User.DateSignup).IsEqualTo(client.User!.DateSignup.ToString(Constants.LongFormatDate));
        Check.That(dto.Object.User.BirthDate).IsEqualTo(client.User!.Birthdate.ToString(Constants.ShortFormatDate));
        Check.That(dto.Object.User.Nationality).IsEqualTo(client.User!.Nationality);

        StatisticDto statisticDto = dto.Object.Statistic;
        Check.That(statisticDto.NumberOfGamePlayed).IsEqualTo(0);
        Check.That(statisticDto.NumberOfGameWon).IsEqualTo(0);
        Check.That(statisticDto.NumberOfGameLost).IsEqualTo(0);
    }

    [Then(@"Le client (.*) a bien modifié ses informations")]
    public void ThenLeClientABienModifieSesInformations(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        MessageFrame frame = client.GetLastMessageFrameByCommandType(FrameCommandType.Response);
        Check.That(frame.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(frame.SubCommandType).IsEqualTo(FrameCommandType.GetInfoProfile);

        ResponseObjectDto<InfoProfileDto> dto = VerifyOkResultForClient<ResponseObjectDto<InfoProfileDto>>(client);

        Check.That(dto.Object.User.Login).IsEqualTo(client.User!.Login);
        Check.That(dto.Object.User.Login).IsEqualTo(newPseudo);

        Check.That(dto.Object.User.BirthDate).IsEqualTo(client.User!.Birthdate.ToString(Constants.ShortFormatDate));
        Check.That(dto.Object.User.BirthDate).IsEqualTo(newBirthdate);

        Check.That(dto.Object.User.Nationality).IsEqualTo(client.User!.Nationality);

        Check.That(dto.Object.Statistic).IsNotNull();
    }

    [Then(@"Le client (.*) a bien modifié son mot de passe")]
    public async Task ThenLeClientABienModifieSonMotDePasse(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        UserEntity user = await DbContext.Users.FirstAsync(u => u.Id == client.User!.Id);
        Check.That(VerifyPassword(user, "GuigsLeGuigs1")).IsEqualTo(true);
    }

    [Then(@"Le client (.*) reçoit bien les informations du client (.*)")]
    public void ThenLeClientRecoitBienLesInformationsDuClient(int clientId1, int clientId2)
    {
        ClientMock client1 = GetClientWithId(clientId1);
        ClientMock client2 = GetClientWithId(clientId2);
        MessageFrame frame = client1.GetMessageFrameByCommandType(FrameCommandType.Response);
        Check.That(frame.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(frame.SubCommandType).IsEqualTo(FrameCommandType.GetOtherUserInfo);

        ResponseObjectDto<OtherUserInfoDto> dto = VerifyOkResultForClient<ResponseObjectDto<OtherUserInfoDto>>(client1);
        Check.That(dto.Object.Login).IsEqualTo(client2.User!.Login);
        Check.That(dto.Object.Score).IsEqualTo(client2.User!.Score);
        Check.That(dto.Object.Nationality).IsEqualTo(client2.User!.Nationality);
    }

    public static bool VerifyPassword(UserEntity user, string password)
    {
        return PasswordHasher.Verify(password, user.Password);
    }
}