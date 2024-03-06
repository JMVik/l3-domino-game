using Web.Implementations;

namespace UnitTests;

public class MessageFrameTests
{
    [Fact]
    public void ValidateEncodeDecode()
    {
        MessageFrame originalFrame = new(1, 9, "abc123", 10, "Hello");
        MessageFrameProcess originalFrameProcess = new(originalFrame);

        string base64data = originalFrameProcess.Encode();
        MessageFrame decodedFrame = (MessageFrame)new MessageFrameProcess().Decode(base64data);

        Check.That(originalFrame.IdCmd).IsEqualTo(decodedFrame.IdCmd);
        Check.That(originalFrame.IdClient).IsEqualTo(decodedFrame.IdClient);
        Check.That(originalFrame.TokenClient).IsEqualTo(decodedFrame.TokenClient);
        Check.That(originalFrame.MessageSize).IsEqualTo(decodedFrame.MessageSize);
        Check.That(originalFrame.Message).IsEqualTo(decodedFrame.Message);
    }

    [Fact]
    public void InvalidateEncodeDecode()
    {
        string invalidBase64data = "invalidBase64data";

        Check.ThatCode(() => new MessageFrameProcess().Decode(invalidBase64data))
            .Throws<Exception>();
    }
}
