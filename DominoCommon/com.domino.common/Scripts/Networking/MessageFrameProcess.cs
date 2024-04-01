using System;
using System.Linq;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public static class MessageFrameProcess
    {
        // CommandId (int) + UserId (long) + Message Size (int) + Token (16) + Empty Message (1) 
        private const int MinimalFrameSize = sizeof(int) + sizeof(long) + sizeof(int) + 16 + 1; 

        public static byte[] Encode(MessageFrame frame)
        {
            byte[] idCmdBytes = BitConverter.GetBytes((int)frame.CommandType);
            byte[] idUserBytes = BitConverter.GetBytes(frame.UserId);
            byte[] tokenClientBytes = frame.TokenClient.ToByteArray();
            byte[] messageBytes = Encoding.UTF8.GetBytes(frame.Message);
            byte[] messageSizeBytes = BitConverter.GetBytes(frame.FrameSize);

            return idCmdBytes
                .Concat(idUserBytes)
                .Concat(messageSizeBytes)
                .Concat(tokenClientBytes)
                .Concat(messageBytes)
                .ToArray();
        }

        public static MessageFrame Decode(byte[] frameData)
        {
            if (frameData.Length < MinimalFrameSize)
            {
                throw new FrameFormatException($"Size of the frame must be higher than {MinimalFrameSize} bytes");
            }

            byte[] idCmdBytes = frameData.GetFrameByte(FrameFields.CommandId);
            byte[] idClientBytes = frameData.GetFrameByte(FrameFields.UserId);
            byte[] tokenClientBytes = frameData.GetFrameByte(FrameFields.TokenClient);
            byte[] messageBytes = frameData.GetFrameByte(FrameFields.Message);

            FrameCommandType idCmd = (FrameCommandType)BitConverter.ToInt32(idCmdBytes, 0);
            long userId = BitConverter.ToInt64(idClientBytes, 0);
            Guid tokenClient = new Guid(tokenClientBytes);
            string message = Encoding.UTF8.GetString(messageBytes);

            return new MessageFrame(idCmd, userId, tokenClient, message);
        }
    }
}
