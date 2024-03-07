using Web.Implementations;

namespace Web.Interfaces;

public interface IMessageFrameProcess
{
    string Encode();
    MessageFrame Decode(string base64data);
}
