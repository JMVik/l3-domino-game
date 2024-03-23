using Application.Exceptions;
using DominoCommon.com.domino.common.Scripts.Networking;
using Infrastructure.Services;

namespace UnitTests;

public class ServerCommandHandlerTests
{
    [Fact]
    public void ValidGetAction()
    {
        MessageFrame frame = new(FrameCommandType.Connexion, "email,motdepasse");
        Func<MessageFrame, bool> function = ServerCommandHandler.GetAction(frame);

        Func<MessageFrame, bool> expectedFunction = ServerCommandHandler.ConnexionAction;

        Check.That(function).IsEqualTo(expectedFunction);
    }

    [Fact]
    public void InvalidGetAction()
    {
        MessageFrame frame = new(FrameCommandType.Deconnexion, "jeveuxpartir");

        Check.ThatCode(() => ServerCommandHandler.GetAction(frame))
            .Throws<CmdIdNotExistingException>();
    }
}
