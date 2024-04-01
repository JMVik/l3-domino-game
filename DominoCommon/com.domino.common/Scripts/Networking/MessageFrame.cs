using System;
using System.Linq;
using System.Text;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;

namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public class MessageFrame
    {
        public const int BufferSize = 2048;

        private const int NumberOfByteForFrameSize = 4;
        private const int NumberOfByteOfGuid = 16;

        public FrameCommandType CommandType { get; }
        public long UserId { get; }
        public int FrameSize { get; private set; }
        public Guid TokenClient { get; }
        public string Message { get; }

        public MessageFrame(FrameCommandType commandType, string message)
        {
            CommandType = commandType;
            TokenClient = new byte[NumberOfByteOfGuid].GuidWithOnlyZero();
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public MessageFrame(FrameCommandType commandType, long userId, Guid tokenClient, string message)
        {
            CommandType = commandType;
            UserId = userId;
            TokenClient = tokenClient;
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public int CalculateFrameSize()
        {
            byte[] idCmdBytes = BitConverter.GetBytes((int)CommandType);
            byte[] idClientBytes = BitConverter.GetBytes(UserId);
            byte[] tokenClientBytes = TokenClient.ToByteArray();
            byte[] messageBytes = Encoding.UTF8.GetBytes(Message);

            int frameSize = idCmdBytes.Length + idClientBytes.Length + tokenClientBytes.Length + messageBytes.Length + NumberOfByteForFrameSize;

            return frameSize;
        }

        public T GetObjectFromMessage<T>()
        {
            return Message.FromJsonToObject<T>();
        }

        public override string ToString()
        {
            return $"MessageFrame of type {CommandType}";
        }
    }

    public static class MessageFrameExtensionMethods
    {
        /// <summary>
        /// Get the portion of the frame which concerns <param name="field">the field</param>
        /// 0th  - 3th  bytes (4 bytes size) => Command Id
        /// 4th  - 11th bytes (8 bytes size) => User id 
        /// 12th - 15th bytes (4 bytes size) => Message size
        /// 16th - 31th bytes (16 bytes size) => Token
        /// 32th - xxth bytes (XX bytes size) => Message
        /// </summary>
        public static byte[] GetFrameByte(this byte[] frameData, FrameFields field)
        {
            switch (field)
            {
                case FrameFields.CommandId:
                    return frameData.Skip(0).Take(sizeof(int)).ToArray();
                case FrameFields.UserId:
                    return frameData.Skip(4).Take(sizeof(long)).ToArray();
                case FrameFields.FrameSize:
                    return frameData.Skip(12).Take(sizeof(int)).ToArray();
                case FrameFields.TokenClient:
                    return frameData.Skip(16).Take(16).ToArray();
                case FrameFields.Message:
                    return frameData.Skip(32).ToArray();
                default:
                    throw new ArgumentException("Unknown frame field");
            }
        }

        public static Guid GuidWithOnlyZero(this byte[] bytes)
        {
            return new Guid(bytes);
        }
    }
}