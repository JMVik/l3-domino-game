using Web.interfaces;

namespace Web.Implementations;

public class MessageFrame : IMessageFrame
{
    public int IdCmd {  get; set; }
    public int IdClient { get; set; }
    public string? TokenClient { get; set; }
    public int MessageSize { get; set; }
    public string? Message { get; set; }

    public MessageFrame()
    {
        this.IdCmd = 0;
        this.IdClient = 0;
        this.TokenClient = null;
        this.MessageSize = 0;
        this.Message = null;
    }

    public MessageFrame(int IdCmd, int IdClient, string? TokenClient, int MessageSize, string? Message)
    {
        this.IdCmd = IdCmd;
        this.IdClient = IdClient;
        this.TokenClient = TokenClient;
        this.MessageSize = MessageSize;
        this.Message = Message;
    }
}
