using System.Text;
using Web.interfaces;

namespace Web.Implementations;

public class MessageFrame : IMessageFrame
{
    private int idCmd {  get; set; }
    private int idClient { get; set; }
    private string? tokenClient { get; set; }
    private int messageSize { get; set; }
    private string? message { get; set; }

    public MessageFrame()
    {
        this.idCmd = 0;
        this.idClient = 0;
        this.tokenClient = null;
        this.messageSize = 0;
        this.message = null;
    }

    public MessageFrame(int idCmd, int idClient, string? tokenClient, int messageSize, string? message)
    {
        this.idCmd = idCmd;
        this.idClient = idClient;
        this.tokenClient = tokenClient;
        this.messageSize = messageSize;
        this.message = message;
    }

    public string Encode()
    {
        string frame = $"{idCmd},{idClient},{tokenClient},{messageSize},{message}";
        byte[] data = Encoding.UTF8.GetBytes(frame);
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
            idCmd = int.Parse(parts[0]),
            idClient = int.Parse(parts[1]),
            tokenClient = parts[2],
            messageSize = int.Parse(parts[3]),
            message = parts[4]
        };
    }
}
