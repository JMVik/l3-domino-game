namespace Web.interfaces;

public interface IMessageFrameProcess
{
    string Encode();
    object Decode(string base64data);
}
