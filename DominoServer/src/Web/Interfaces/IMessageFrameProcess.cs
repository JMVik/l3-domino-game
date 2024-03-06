namespace Web.interfaces;

public interface IMessageFrameProcess
{
    string Encode();
    IMessageFrame Decode(string base64data);
}
