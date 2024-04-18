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
        public FrameCommandType SubCommandType { get; } = FrameCommandType.None;
        public long UserId { get; }
        public int FrameSize { get; private set; }
        public Guid TokenClient { get; }
        public string Message { get; }

        public MessageFrame(FrameCommandType commandType, string message)
        {
            CommandType = commandType;
            TokenClient = GuidWithOnlyZeros;
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public MessageFrame(FrameCommandType commandType, FrameCommandType subCommandType, string message)
        {
            CommandType = commandType;
            SubCommandType = subCommandType;
            TokenClient = GuidWithOnlyZeros;
            Message = message;
            FrameSize = CalculateFrameSize();
        }

        public MessageFrame(FrameCommandType commandType, FrameCommandType subCommandType, long userId, Guid tokenClient, string message)
        {
            CommandType = commandType;
            SubCommandType = subCommandType;
            UserId = userId;
            TokenClient = tokenClient;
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
            byte[] idSubCmbBytes = BitConverter.GetBytes((int)SubCommandType);
            byte[] idClientBytes = BitConverter.GetBytes(UserId);
            byte[] tokenClientBytes = TokenClient.ToByteArray();
            byte[] messageBytes = Encoding.UTF8.GetBytes(Message);

            return idCmdBytes.Length + idSubCmbBytes.Length + idClientBytes.Length + tokenClientBytes.Length + messageBytes.Length + NumberOfByteForFrameSize;
        }

        public T GetObjectFromMessage<T>()
        {
            return Message.FromJsonToObject<T>();
        }

        public override string ToString()
        {
            return $"MessageFrame of type {CommandType}";
        }

        private static Guid GuidWithOnlyZeros => new Guid(new byte[NumberOfByteOfGuid]);
    }

    public static class MessageFrameExtensionMethods
    {
        /// <summary>
        /// Get the portion of the frame which concerns <param name="field">the field</param>
        /// 0th  - 3th  bytes (4 bytes size) => Command Id
        /// 4th  - 7th  bytes (4 bytes size) => Sub Command Id
        /// 8th  - 15th bytes (8 bytes size) => User id 
        /// 16th - 19th bytes (4 bytes size) => Frame size
        /// 20th - 35th bytes (16 bytes size) => Token
        /// 36th - xxth bytes (XX bytes size) => Message
        /// </summary>
        public static byte[] GetFrameByte(this byte[] frameData, FrameFields field)
        {
            switch (field)
            {
                case FrameFields.CommandId:
                    return frameData.Skip(0).Take(sizeof(int)).ToArray();
                case FrameFields.SubCommandId:
                    return frameData.Skip(4).Take(sizeof(int)).ToArray();
                case FrameFields.UserId:
                    return frameData.Skip(8).Take(sizeof(long)).ToArray();
                case FrameFields.FrameSize:
                    return frameData.Skip(16).Take(sizeof(int)).ToArray();
                case FrameFields.TokenClient:
                    return frameData.Skip(20).Take(16).ToArray();
                case FrameFields.Message:
                    return frameData.Skip(36).ToArray();
                default:
                    throw new ArgumentException("Unknown frame field");
            }
        }
    }
}