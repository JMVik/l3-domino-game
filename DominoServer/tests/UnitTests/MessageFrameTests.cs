using Web.Implementations;

namespace UnitTests;

public class MessageFrameTests
{
    [Fact]
    public void ValidateConnexionEncodeDecode()
    {
        MessageFrame connexionFrame = new("Connexion", 5, null, null);
        MessageFrameProcess connexionFrameProcess = new(connexionFrame);

        string frameData = connexionFrameProcess.Encode();
        MessageFrame decodedFrame = new MessageFrameProcess().Decode(frameData);

        Check.That(connexionFrame.IdCmd).IsEqualTo(decodedFrame.IdCmd);
        Check.That(connexionFrame.IdClient).IsEqualTo(decodedFrame.IdClient);
        Check.That(connexionFrame.MessageSize).IsEqualTo(decodedFrame.MessageSize);
        Check.That(decodedFrame.MessageSize).IsEqualTo(12);
    }

    [Fact]
    public void ValidateDefaultEncodeDecode()
    {
        MessageFrame originalFrame = new("Default", 9, "abc123", "Hello Guillaume!");
        MessageFrameProcess originalFrameProcess = new(originalFrame);

        string frameData = originalFrameProcess.Encode();
        MessageFrame decodedFrame = new MessageFrameProcess().Decode(frameData);

        Check.That(originalFrame.IdCmd).IsEqualTo(decodedFrame.IdCmd);
        Check.That(originalFrame.IdClient).IsEqualTo(decodedFrame.IdClient);
        Check.That(originalFrame.MessageSize).IsEqualTo(decodedFrame.MessageSize);
        Check.That(originalFrame.TokenClientSize).IsEqualTo(decodedFrame.TokenClientSize);
        Check.That(originalFrame.TokenClient).IsEqualTo(decodedFrame.TokenClient);
        Check.That(originalFrame.Message).IsEqualTo(decodedFrame.Message);
        Check.That(decodedFrame.MessageSize).IsGreaterOrEqualThan(16);
    }

    [Fact]
    public void InvalidConvertStringEnum()
    {
        Check.ThatCode(() => new MessageFrame("Test", 5, null, null))
            .Throws<Exception>();
    }

    [Fact]
    public void InvalidEncodeDecode()
    {
        string invalidFrameData = "invalidFrameData";

        Check.ThatCode(() => new MessageFrameProcess().Decode(invalidFrameData))
            .Throws<Exception>();
    }
}
