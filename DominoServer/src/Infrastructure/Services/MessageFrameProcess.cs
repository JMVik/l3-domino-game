using System.Text;

using Application.Enums;
using Infrastructure.Exceptions;

namespace Infrastructure.Services;

public static class MessageFrameProcess
{
    private const int MinimalFrameSize = 29;

    public static byte[] Encode(MessageFrame frame)
    {
        byte[] idCmdBytes = BitConverter.GetBytes((int)frame.IdCmd);
        byte[] idClientBytes = BitConverter.GetBytes(frame.IdClient);
        byte[] tokenClientBytes = frame.TokenClient.ToByteArray();
        byte[] messageBytes = Encoding.UTF8.GetBytes(frame.Message);
        byte[] messageSizeBytes = BitConverter.GetBytes(frame.FrameSize);

        return [.. idCmdBytes, .. idClientBytes, .. messageSizeBytes, .. tokenClientBytes, .. messageBytes];
    }

    public static MessageFrame Decode(byte[] frameData)
    {
        if (frameData.Length < MinimalFrameSize)
        {
            throw new FrameFormatException($"Size of the frame must be higher than {MinimalFrameSize} bytes");
        }

        byte[] idCmdBytes = frameData.GetFrameByte(FrameFields.IdCmd);
        byte[] idClientBytes = frameData.GetFrameByte(FrameFields.IdClient);
        byte[] tokenClientBytes = frameData.GetFrameByte(FrameFields.TokenClient);
        byte[] messageBytes = frameData.GetFrameByte(FrameFields.Message);

        FrameCommandType idCmd = (FrameCommandType)BitConverter.ToInt32(idCmdBytes, 0);
        int idClient = BitConverter.ToInt32(idClientBytes, 0);
        Guid tokenClient = new(tokenClientBytes);
        string message = Encoding.UTF8.GetString(messageBytes);

        return new MessageFrame(idCmd, idClient, tokenClient, message);
    }
}
