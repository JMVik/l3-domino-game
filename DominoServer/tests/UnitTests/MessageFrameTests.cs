using Web.Implementations;
using Web.interfaces;

namespace UnitTests;

public class MessageFrameTests
{
    [Fact]
    public void ValidateEncodeDecode()
    {
        MessageFrame ogFrame = new(1, 9, "abc123", 10, "Hello");
        MessageFrameProcess ogFrameProcess = new(ogFrame);

        string base64data = ogFrameProcess.Encode();
        IMessageFrame decodedFrame = new MessageFrameProcess().Decode(base64data);

        Check.That(ogFrame.IdCmd).IsEqualTo(decodedFrame.IdCmd);
        Check.That(ogFrame.IdClient).IsEqualTo(decodedFrame.IdClient);
        Check.That(ogFrame.TokenClient).IsEqualTo(decodedFrame.TokenClient);
        Check.That(ogFrame.MessageSize).IsEqualTo(decodedFrame.MessageSize);
        Check.That(ogFrame.Message).IsEqualTo(decodedFrame.Message);
    }

    [Fact]
    public void InvalidateEncodeDecode()
    {
        string invalidBase64data = "invalidBase64data";

        Check.ThatCode(() => new MessageFrameProcess().Decode(invalidBase64data))
            .Throws<Exception>();
    }
}
