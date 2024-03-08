using System.Text;
using Web.Exceptions;

namespace Web.Implementations;

public class MessageFrame
{
    public FrameId.Cmd IdCmd { get; private set; }
    public int IdClient { get; private set; }
    public int MessageSize { get; private set; }
    public int TokenClientSize { get; private set; }
    public string? TokenClient { get; private set; }
    public string? Message { get; private set; }

    public MessageFrame()
    {
        IdCmd = FrameId.Cmd.Default;
    }

    public MessageFrame(string idCmdString, int idClient, string? tokenClient, string? message)
    {
        bool successConvert = Enum.TryParse(idCmdString, out FrameId.Cmd idCmd);
        if (!successConvert)
        {
            throw new ConverterStringEnumException();
        }
        IdCmd = idCmd;
        IdClient = idClient;

        switch (IdCmd)
        {
            case FrameId.Cmd.Connexion:
                MessageSize = CalculateMessageSize(IdCmd, IdClient, null, null);
                break;

            default:
                MessageSize = CalculateMessageSize(IdCmd, IdClient, tokenClient, message);
                TokenClient = tokenClient ?? "Unknown TokenClient";
                TokenClientSize = TokenClient.Length;
                Message = message ?? "Unknown Message";
                break;
        }
    }

    public static int CalculateMessageSize(FrameId.Cmd idCmd, int idClient, string? tokenClient, string? message)
    {
        byte[] idCmdBytes = BitConverter.GetBytes((int)idCmd);
        byte[] idClientBytes = BitConverter.GetBytes(idClient);

        int frameSize;

        switch (idCmd)
        {
            case FrameId.Cmd.Connexion:
                frameSize = idCmdBytes.Length + idClientBytes.Length + 4;
                break;
            default:
                byte[] messageBytes = Encoding.UTF8.GetBytes(message ?? "Unknown Message");
                byte[] tokenClientBytes = Encoding.UTF8.GetBytes(tokenClient ?? "Unknown TokenClient");

                frameSize = idCmdBytes.Length + idClientBytes.Length + tokenClientBytes.Length + messageBytes.Length + 8;
                break;
        }
        return frameSize;
    }
}
