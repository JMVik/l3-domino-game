using System.Text;
using Web.Exceptions;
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
        string givenFrame;
        int frameSize;

        switch (frame.IdCmd)
        {
            case 2:
                frameSize = Encoding.UTF8.GetByteCount($"{frame.IdCmd},{frame.IdClient}");
                givenFrame = $"{frame.IdCmd},{frame.IdClient},{frameSize}";
                break;

            default:
                frameSize = Encoding.UTF8.GetByteCount($"{frame.IdCmd},{frame.IdClient},{frame.TokenClient},{frame.Message}");
                givenFrame = $"{frame.IdCmd},{frame.IdClient},{frame.TokenClient},{frameSize},{frame.Message}";
                break;
        }

        byte[] data = Encoding.UTF8.GetBytes(givenFrame);
        return Convert.ToBase64String(data);
    }

    public object Decode(string base64data)
    {
        byte[] data = Convert.FromBase64String(base64data);
        string frame = Encoding.UTF8.GetString(data);
        string[] parts = frame.Split(',');

        MessageFrame receivedFrame = new();

        switch (int.Parse(parts[0]))
        {
            case 2:
                if (parts.Length != 3)
                {
                    throw new FrameFormatException();
                }
                return new MessageFrame(int.Parse(parts[0]), int.Parse(parts[1]), null, int.Parse(parts[2]), null);

            default:
                if (parts.Length != 5)
                {
                    throw new FrameFormatException();
                }

                return new MessageFrame(int.Parse(parts[0]), int.Parse(parts[1]), parts[2], int.Parse(parts[3]), parts[4]);
        }
    }
}
