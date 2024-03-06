using System.Text;
using Web.interfaces;

namespace Web.Implementations;

public class MessageFrameProcess : IMessageFrameProcess
{
    private readonly MessageFrame frame;

    public MessageFrameProcess()
    {
        frame = new MessageFrame();
    }

    public MessageFrameProcess(MessageFrame frame)
    {
        this.frame = frame;
    }

    public string Encode()
    {
        string givenFrame = $"{frame.IdCmd},{frame.IdClient},{frame.TokenClient},{frame.MessageSize},{frame.Message}";
        byte[] data = Encoding.UTF8.GetBytes(givenFrame);
        return Convert.ToBase64String(data);
    }

    public IMessageFrame Decode(string base64data)
    {
        byte[] data = Convert.FromBase64String(base64data);
        string frame = Encoding.UTF8.GetString(data);
        string[] parts = frame.Split(',');

        if (parts.Length != 5)
        {
            throw new Exception("Invalid message frame format");
        }

        return new MessageFrame
        {
            IdCmd = int.Parse(parts[0]),
            IdClient = int.Parse(parts[1]),
            TokenClient = parts[2],
            MessageSize = int.Parse(parts[3]),
            Message = parts[4]
        };
    }
}
