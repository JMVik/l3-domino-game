using System.Text;
using Web.Exceptions;

namespace Web.Implementations;

public class MessageFrame
{
    public FrameId.Cmd IdCmd { get; private set; }
    public int IdClient { get; private set; }
    public string? TokenClient { get; private set; }
    public int MessageSize { get; private set; }
    public string? Message { get; private set; }

    public MessageFrame()
    {
        IdCmd = FrameId.Cmd.Default;
    }

    public MessageFrame(string IdCmdString, int IdClient, string? TokenClient, string? Message)
    {
        bool successConvert = Enum.TryParse(IdCmdString, out FrameId.Cmd idCmd);
        if (!successConvert)
        {
            throw new ConverterStringEnumException();
        }
        IdCmd = idCmd;
        this.IdClient = IdClient;

        switch (IdCmd)
        {
            case FrameId.Cmd.Connexion:
                MessageSize = Encoding.UTF8.GetByteCount($"{IdCmd},{IdClient}");
                break;

            default:
                this.TokenClient = TokenClient;
                MessageSize = Encoding.UTF8.GetByteCount($"{IdCmd},{IdClient},{TokenClient},{Message}"); ;
                this.Message = Message;
                break;
        }
    }
}
