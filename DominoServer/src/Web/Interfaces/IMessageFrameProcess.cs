using Web.Implementations;

namespace Web.interfaces;

public interface IMessageFrameProcess
{
    string Encode();
    MessageFrame Decode(string base64data);
}
