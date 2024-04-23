using DominoCommon.com.domino.common.Scripts.Networking;

namespace UnitTests;

public class MessageFrameTests
{
    private const int MinimalFrameSize = 37;

    [Fact]
    public void ValidateConnexionEncodeDecode()
    {
        MessageFrame connexionFrame = new(FrameCommandType.Connection, "identifiant et mot de passe");

        byte[] frameData = MessageFrameProcess.Encode(connexionFrame);
        MessageFrame decodedFrame = MessageFrameProcess.Decode(frameData);

        Check.That(connexionFrame.CommandType).IsEqualTo(decodedFrame.CommandType);
        Check.That(connexionFrame.Message).IsEqualTo(decodedFrame.Message);
        Check.That(connexionFrame.FrameSize).IsEqualTo(decodedFrame.FrameSize);
        Check.That(decodedFrame.FrameSize).IsGreaterOrEqualThan(MinimalFrameSize);
    }

    [Fact]
    public void ValidateDefaultEncodeDecode()
    {
        MessageFrame originalFrame = new(FrameCommandType.None, FrameCommandType.None, 9, new Guid(), "Hello Guillaume!");

        byte[] frameData = MessageFrameProcess.Encode(originalFrame);
        MessageFrame decodedFrame = MessageFrameProcess.Decode(frameData);

        Check.That(originalFrame.CommandType).IsEqualTo(decodedFrame.CommandType);
        Check.That(originalFrame.UserId).IsEqualTo(decodedFrame.UserId);
        Check.That(originalFrame.FrameSize).IsEqualTo(decodedFrame.FrameSize);
        Check.That(originalFrame.TokenClient).IsEqualTo(decodedFrame.TokenClient);
        Check.That(originalFrame.Message).IsEqualTo(decodedFrame.Message);
        Check.That(decodedFrame.FrameSize).IsGreaterOrEqualThan(MinimalFrameSize);
    }

    [Fact]
    public void InvalidEncodeDecode()
    {
        byte[] invalidFrameData = new byte[MinimalFrameSize - 1];

        Check.ThatCode(() => MessageFrameProcess.Decode(invalidFrameData))
            .Throws<FrameFormatException>()
            .WithMessage($"Size of the frame must be higher than {MinimalFrameSize} bytes");

        byte[] validFrameData = new byte[MinimalFrameSize];
        Check.ThatCode(() => MessageFrameProcess.Decode(validFrameData))
            .DoesNotThrow();
    }
}
