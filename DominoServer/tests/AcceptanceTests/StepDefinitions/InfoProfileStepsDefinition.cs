using CommonTests.Fixtures;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

namespace AcceptanceTests.StepDefinitions;

[Binding]
[Scope(Feature = "InfoProfile")]
public class InfoProfileStepsDefinition : BaseStepsDefinition
{
    protected InfoProfileStepsDefinition(ScenarioContext context) : base(context)
    {
        RegisterHandlers();
    }

    [When("Le client (.*) demande à accéder à ses informations")]
    public async Task WhenLeClientDemandeAAccederASesInformations(int clientId)
    {
        await SendRequest(MessageFrameBuilder.InfoProfileFrame(), GetClientWithId(clientId));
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
    }
}