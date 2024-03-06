using System.Text;

namespace Web.Implementations;

public class MessageFrame
{
    public enum CommandId
    {
        Default = 1,
        Connexion = 2, /* Used when a client wants to connect to the server  */
    }

    public int IdCmd { get; private set; }
    public int IdClient { get; private set; }
    public string? TokenClient { get; private set; }
    public int MessageSize { get; private set; }
    public string? Message { get; private set; }

    public MessageFrame()
    {
        this.IdCmd = (int)CommandId.Default;
        this.IdClient = 0;
        this.TokenClient = null;
        this.MessageSize = 0;
        this.Message = null;
    }

    public MessageFrame(int IdCmd, int IdClient, string? TokenClient, string? Message)
    {
        switch (IdCmd)
        {
            case 2:
                this.IdCmd = IdCmd;
                this.IdClient = IdClient;
                MessageSize = Encoding.UTF8.GetByteCount($"{IdCmd},{IdClient}");
                break;

            default:
                this.IdCmd = IdCmd;
                this.IdClient = IdClient;
                this.TokenClient = TokenClient;
                MessageSize = Encoding.UTF8.GetByteCount($"{IdCmd},{IdClient},{TokenClient},{Message}"); ;
                this.Message = Message;
                break;
        }
    }
}
