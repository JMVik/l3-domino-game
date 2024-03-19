using System;
using System.Linq;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public class MessageFrame
    {
        private const int NumberOfByteForFrameSize = 4;
        private const int NumberOfByteOfGuid = 16;

        public FrameCommandType IdCmd { get; private set; }
        public int IdClient { get; private set; }
        public int FrameSize { get; private set; }
        public Guid TokenClient { get; private set; }
        public string Message { get; private set; }

        public MessageFrame(FrameCommandType idCmd, string message)
        {
            IdCmd = idCmd;
            TokenClient = new byte[NumberOfByteOfGuid].GuidWithOnlyZero();
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public MessageFrame(FrameCommandType idCmd, int idClient, Guid tokenClient, string message)
        {
            IdCmd = idCmd;
            IdClient = idClient;
            TokenClient = tokenClient;
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public int CalculateFrameSize()
        {
            byte[] idCmdBytes = BitConverter.GetBytes((int)IdCmd);
            byte[] idClientBytes = BitConverter.GetBytes(IdClient);
            byte[] tokenClientBytes = TokenClient.ToByteArray();
            byte[] messageBytes = Encoding.UTF8.GetBytes(Message);

            int frameSize = idCmdBytes.Length + idClientBytes.Length + tokenClientBytes.Length + messageBytes.Length + NumberOfByteForFrameSize;

            return frameSize;
        }
    }

    public static class MessageFrameExtensionMethods
    {
        public static byte[] GetFrameByte(this byte[] frameData, FrameFields field)
        {
            byte[] resultArray;
            switch (field)
            {
                case FrameFields.IdCmd:
                    resultArray = frameData.Skip(0).Take(4).ToArray();
                    break;
                case FrameFields.IdClient:
                    resultArray = frameData.Skip(4).Take(4).ToArray();
                    break;
                case FrameFields.FrameSize:
                    resultArray = frameData.Skip(8).Take(4).ToArray();
                    break;
                case FrameFields.TokenClient:
                    resultArray = frameData.Skip(12).Take(16).ToArray();
                    break;
                case FrameFields.Message:
                    resultArray = frameData.Skip(28).ToArray();
                    break;
                default:
                    throw new ArgumentException("Unknown frame field");
            }
            return resultArray;
        }

        public static Guid GuidWithOnlyZero(this byte[] bytes)
        {
            return new Guid(bytes);
        }
    }
}