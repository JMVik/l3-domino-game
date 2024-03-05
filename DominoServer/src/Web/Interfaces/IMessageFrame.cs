namespace Web.interfaces;

public interface IMessageFrame
{
    string Encode();
    IMessageFrame Decode(string base64data);
}
