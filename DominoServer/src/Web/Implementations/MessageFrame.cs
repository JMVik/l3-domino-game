using System.Text;

namespace Web.Implementations;

public class MessageFrame
{
    public enum FrameIdCmd
    {
        Default = 1,
        Connexion = 2, /* Used when a client wants to connect to the server  */
    }

    public FrameIdCmd IdCmd { get; private set; }
    public int IdClient { get; private set; }
    public string? TokenClient { get; private set; }
    public int MessageSize { get; private set; }
    public string? Message { get; private set; }

    public MessageFrame()
    {
        this.IdCmd = FrameIdCmd.Default;
        this.IdClient = 0;
        this.TokenClient = null;
        this.MessageSize = 0;
        this.Message = null;
    }

    public MessageFrame(FrameIdCmd IdCmd, int IdClient, string? TokenClient, string? Message)
    {
        this.IdCmd = IdCmd;
        this.IdClient = IdClient;

        switch (IdCmd)
        {
            case FrameIdCmd.Connexion:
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
