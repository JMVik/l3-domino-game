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
        byte[] idCmdBytes = BitConverter.GetBytes((int)frame.IdCmd);
        byte[] idClientBytes = BitConverter.GetBytes(frame.IdClient);
        byte[] tokenClientBytes = Encoding.UTF8.GetBytes(frame.TokenClient ?? "Unknown TokenClient");
        int tokenClientSize = tokenClientBytes.Length;
        byte[] tokenClientSizeBytes = BitConverter.GetBytes(tokenClientSize);
        byte[] messageBytes = Encoding.UTF8.GetBytes(frame.Message ?? "Unknown Message");

        int frameSize = MessageFrame.CalculateMessageSize(frame.IdCmd, frame.IdClient, frame.TokenClient, frame.Message);
        byte[] messageSizeBytes = BitConverter.GetBytes(frameSize);

        byte[] resultFrameBytes;

        switch (frame.IdCmd)
        {
            case FrameId.Cmd.Connexion:
                resultFrameBytes = [.. idCmdBytes, .. idClientBytes, .. messageSizeBytes];
                break;

            default:
                resultFrameBytes = [.. idCmdBytes, .. idClientBytes, .. messageSizeBytes, .. tokenClientSizeBytes, .. tokenClientBytes, .. messageBytes];
                break;
        }
        return Convert.ToBase64String(resultFrameBytes);
    }

    public MessageFrame Decode(string givenFrame)
    {
        byte[] frameData = Convert.FromBase64String(givenFrame);

        if (frameData.Length < 12)
        {
            throw new FrameFormatException();
        }

        byte[] idCmdBytes = frameData.Take(4).ToArray();
        byte[] idClientBytes = frameData.Skip(4).Take(4).ToArray();
        byte[] messageSizeBytes = frameData.Skip(8).Take(4).ToArray();

        FrameId.Cmd idCmd = (FrameId.Cmd)BitConverter.ToInt32(idCmdBytes, 0);
        int idClient = BitConverter.ToInt32(idClientBytes, 0);
        int messageSize = BitConverter.ToInt32(messageSizeBytes, 0);

        switch (idCmd)
        {
            case FrameId.Cmd.Connexion:
                if (messageSize > 12)
                {
                    throw new FrameFormatException();
                }
                return new MessageFrame("Connexion", idClient, null, null);

            default:
                if (messageSize < 16)
                {
                    throw new FrameFormatException();
                }

                byte[] tokenClientSizeBytes = frameData.Skip(12).Take(4).ToArray();
                int tokenClientSize = BitConverter.ToInt32(tokenClientSizeBytes, 0);

                byte[] tokenClientBytes = frameData.Skip(16).Take(tokenClientSize).ToArray();
                byte[] messageBytes = frameData.Skip(16 + tokenClientSize).ToArray();

                string tokenClient = Encoding.UTF8.GetString(tokenClientBytes);
                string message = Encoding.UTF8.GetString(messageBytes);

                return new MessageFrame("Default", idClient, tokenClient, message);
        }
    }
}
