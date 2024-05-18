using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using Infrastructure.Services;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "InfoProfile")]
public class InfoProfileStepsDefinition : BaseStepsDefinition
{
    private string newPseudo = "Guillaume";
    private DateTime newBirthdate = DateTime.Parse("Jan 1, 2009");

    protected InfoProfileStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [When("Le client (.*) demande à accéder à ses informations")]
    public async Task WhenLeClientDemandeAAccederASesInformations(int clientId)
    {
        await SendRequest(MessageFrameBuilder.InfoProfileFrame(), GetClientWithId(clientId));
    }

    [When(@"Le client (.*) demande à modifier ses informations")]
    public async Task WhenLeClientDemandeAModifierSesInformations(int clientId)
    {
        UpdateProfileDto dto = new()
        {
            Pseudo = newPseudo,
            Birthdate = newBirthdate
        };
        await SendRequest(MessageFrameBuilder.UpdateProfileFrame(dto), GetClientWithId(clientId));
    }

    [Then("Le client (.*) reçoit bien ses informations")]
    public void ThenLeClientRecoitBienSesInformations(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.Response);
        Check.That(frame.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(frame.SubCommandType).IsEqualTo(FrameCommandType.GetInfoProfile);

        ResponseObjectDto<InfoProfileDto> dto = VerifyOkResultForClient<ResponseObjectDto<InfoProfileDto>>(client);
        Check.That(dto.Object.Email).IsEqualTo(client.User!.Email);
        Check.That(dto.Object.Login).IsEqualTo(client.User!.Login);
        Check.That(dto.Object.Score).IsEqualTo(client.User!.Score);
        Check.That(dto.Object.DateSignup).IsEqualTo(client.User!.DateSignup);
        Check.That(dto.Object.Birthdate).IsEqualTo(client.User!.Birthdate);
        Check.That(dto.Object.Nationality).IsEqualTo(client.User!.Nationality);
    }

    [Then(@"Le client (.*) a bien modifié ses informations")]
    public void ThenLeClientABienModifieSesInformations(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        MessageFrame frame = client.GetMessageFrameByCommandType(FrameCommandType.Response);
        Check.That(frame.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(frame.SubCommandType).IsEqualTo(FrameCommandType.GetInfoProfile);

        ResponseObjectDto<InfoProfileDto> dto = VerifyOkResultForClient<ResponseObjectDto<InfoProfileDto>>(client);
        Check.That(dto.Object.Login).IsEqualTo(client.User!.Login);
        Check.That(dto.Object.Login).IsEqualTo(newPseudo);
        Check.That(dto.Object.Birthdate).IsEqualTo(client.User!.Birthdate);
        Check.That(dto.Object.Birthdate).IsEqualTo(newBirthdate);
    }
}