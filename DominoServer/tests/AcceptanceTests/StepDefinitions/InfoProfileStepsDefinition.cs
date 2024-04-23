using CommonTests.Fixtures;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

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
        await SendRequest(MessageFrameHelper.InfoProfileFrame(), GetClientWithId(clientId));
    }

    [Then("Le client (.*) reçoit bien ses informations")]
    public void ThenLeClientRecoitBienSesInformations(int clientId)
    {
        ClientMock client = GetClientWithId(clientId);
        Check.That(client.FrameSended!.CommandType).IsEqualTo(FrameCommandType.Response);
        Check.That(client.FrameSended!.SubCommandType).IsEqualTo(FrameCommandType.GetInfoProfile);
        ResponseObjectDto<InfoProfileDto> dto = VerifyOkResultForClient<ResponseObjectDto<InfoProfileDto>>(client);
        Check.That(dto.Object.Email).IsEqualTo(client.User!.Email);
        Check.That(dto.Object.Login).IsEqualTo(client.User!.Login);
    }
}