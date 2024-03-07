using System.Text;
using Web.Exceptions;

namespace Web.Implementations;

public class MessageFrameProcess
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
        string givenFrame;

        switch (frame.IdCmd)
        {
            case MessageFrame.FrameIdCmd.Connexion:
                givenFrame = $"{(int)frame.IdCmd},{frame.IdClient},{frame.MessageSize}";
                break;

            default:
                givenFrame = $"{(int)frame.IdCmd},{frame.IdClient},{frame.TokenClient},{frame.MessageSize},{frame.Message}";
                break;
        }

        byte[] data = Encoding.UTF8.GetBytes(givenFrame);
        return Convert.ToBase64String(data);
    }

    public MessageFrame Decode(string base64data)
    {
        byte[] data = Convert.FromBase64String(base64data);
        string frame = Encoding.UTF8.GetString(data);
        string[] parts = frame.Split(',');

        switch (int.Parse(parts[0]))
        {
            case (int)MessageFrame.FrameIdCmd.Connexion:
                if (parts.Length != 3)
                {
                    throw new FrameFormatException();
                }
                return new MessageFrame(MessageFrame.FrameIdCmd.Connexion, int.Parse(parts[1]), null, null);

            default:
                if (parts.Length != 5)
                {
                    throw new FrameFormatException();
                }
                return new MessageFrame((MessageFrame.FrameIdCmd)int.Parse(parts[0]), int.Parse(parts[1]), parts[2], parts[4]);
        }
    }
}
