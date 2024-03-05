using System.Reflection;
using Web.Implementations;
using Web.interfaces;

namespace UnitTests;

public class MessageFrameTests
{
    [Fact]
    public void ValidateEncodeDecode()
    {
        MessageFrame ogFrame = new(1, 9, "abc123", 10, "Hello");

        string base64data = ogFrame.Encode();
        IMessageFrame decodedFrame = new MessageFrame().Decode(base64data);

        Assert.Equal(GetPrivateProperty(ogFrame, "idCmd"), GetPrivateProperty(decodedFrame, "idCmd"));
        Assert.Equal(GetPrivateProperty(ogFrame, "idClient"), GetPrivateProperty(decodedFrame, "idClient"));
        Assert.Equal(GetPrivateProperty(ogFrame, "tokenClient"), GetPrivateProperty(decodedFrame, "tokenClient"));
        Assert.Equal(GetPrivateProperty(ogFrame, "messageSize"), GetPrivateProperty(decodedFrame, "messageSize"));
        Assert.Equal(GetPrivateProperty(ogFrame, "message"), GetPrivateProperty(decodedFrame, "message"));
    }

    [Fact]
    public void InvalidateEncodeDecode()
    {
        string invalidBase64data = "InvalidBase64Data";
        
        Assert.Throws<FormatException>(() => new MessageFrame().Decode(invalidBase64data));
    }

    private object? GetPrivateProperty(object obj, string propertyName)
    {
        PropertyInfo? property = obj.GetType().GetProperty(propertyName, BindingFlags.NonPublic | BindingFlags.Instance);
        return property?.GetValue(obj);
    }
}
