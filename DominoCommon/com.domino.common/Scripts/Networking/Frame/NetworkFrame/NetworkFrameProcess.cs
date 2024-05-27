using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame
{
    using System.IO;

    using MessageFrame;

    public static class NetworkFrameProcess
    {
        public static byte[] Encode(NetworkFrame networkFrame, bool? isWebSocket = null)
        {
            byte[] encodedBytes = EncodeBytes(networkFrame);
            if (isWebSocket is null || !isWebSocket.Value)
            {
                return encodedBytes;
            }

            return CreateWebSocketFrame(encodedBytes);
        }

        public static NetworkFrame Decode(byte[] data, bool? isWebSocket = null)
        {
            if (isWebSocket is null)
            {
                string firstBytes = Encoding.UTF8.GetString(data, 0, 6);
                if (firstBytes.StartsWith("GET"))
                {
                    string bytesString = Encoding.UTF8.GetString(data);
                    string webSocketKey = new Regex("Sec-WebSocket-Key: (.*)").Match(bytesString).Groups[1].Value.Trim();
                    return new NetworkFrame(webSocketKey);
                }
            }
            else if (!isWebSocket.Value)
            {
                return DecodeBytes(data);
            }

            try
            {
                // Source code @ https://developer.mozilla.org/en-US/docs/Web/API/WebSockets_API/Writing_WebSocket_server
                _ = (data[0] & 0b10000000) != 0;
                bool mask = (data[1] & 0b10000000) != 0; // must be true, "All messages from the client to the server have this bit set"
                _ = data[0] & 0b00001111; // expecting 1 - text message
                int offset = 2;
                ulong msglen = data[1] & (ulong)0b01111111;

                if (msglen == 126)
                {
                    // bytes are reversed because websocket will print them in Big-Endian, whereas
                    // BitConverter will want them arranged in little-endian on windows
                    msglen = BitConverter.ToUInt16(new[] { data[3], data[2] }, 0);
                    offset = 4;
                }
                else if (msglen == 127)
                {
                    // To test the below code, we need to manually buffer larger messages — since the NIC's autobuffering
                    // may be too latency-friendly for this code to run (that is, we may have only some of the bytes in this
                    // websocket frame available through client.Available).
                    msglen = BitConverter.ToUInt64(new[] { data[9], data[8], data[7], data[6], data[5], data[4], data[3], data[2] }, 0);
                    offset = 10;
                }

                if (mask)
                {
                    byte[] decoded = new byte[msglen];
                    byte[] masks = { data[offset], data[offset + 1], data[offset + 2], data[offset + 3] };
                    offset += 4;

                    for (ulong i = 0; i < msglen; i++)
                    {
                        decoded[i] = (byte)(data[(ulong)offset + i] ^ masks[i % 4]);
                    }

                    return DecodeBytes(decoded);
                }

                return DecodeBytes(data);
            }
            catch
            {
                return new NetworkFrame(0, 0, Guid.Empty, 0, new List<MessageFrame>());
            }
        }

        private static NetworkFrame DecodeBytes(byte[] data)
        {
            byte[] bytesNumberOfFrames = data.GetNetworkFrameByte(NetworkFrameFields.NumberOfFrames);
            short numberOfFrames = BitConverter.ToInt16(bytesNumberOfFrames, 0);

            byte[] bytesUserId = data.GetNetworkFrameByte(NetworkFrameFields.UserId);
            long userId = BitConverter.ToInt64(bytesUserId, 0);

            byte[] bytesTokenClient = data.GetNetworkFrameByte(NetworkFrameFields.TokenClient);
            Guid tokenClient = new Guid(bytesTokenClient);

            byte[] bytesNetworkFrameSize = data.GetNetworkFrameByte(NetworkFrameFields.NetworkFrameSize);
            int networkFrameSize = BitConverter.ToInt32(bytesNetworkFrameSize, 0);

            List<MessageFrame> messageFrames = new List<MessageFrame>();
            int currentOffset = NetworkFrame.IndexFirstFrame;
            for (short i = 0; i < numberOfFrames; i++)
            {
                MessageFrame frame = MessageFrameProcess.Decode(data.Skip(currentOffset).ToArray());
                currentOffset += frame.FrameSize;
                messageFrames.Add(frame);
            }
            return new NetworkFrame(numberOfFrames, userId, tokenClient, networkFrameSize, messageFrames);
        }

        private static byte[] EncodeBytes(NetworkFrame networkFrame)
        {
            byte[] bytesNumberOfFrame = BitConverter.GetBytes(networkFrame.NumberOfFrames);
            byte[] bytesUserId = BitConverter.GetBytes(networkFrame.UserId);
            byte[] bytesTokenClient = networkFrame.TokenClient.ToByteArray();
            byte[] bytesNetworkFrameSize = BitConverter.GetBytes(networkFrame.NetworkFrameSize);

            List<byte[]> messageFramesBytes = new List<byte[]>();
            foreach (MessageFrame messageFrame in networkFrame.Frames)
            {
                messageFramesBytes.Add(MessageFrameProcess.Encode(messageFrame));
            }

            int sizeOfMessageFrames = messageFramesBytes.Sum(segment => segment.Length);
            int currentOffset = 0;
            byte[] bytesMessageFrames = new byte[sizeOfMessageFrames];
            foreach (byte[] messageFrame in messageFramesBytes)
            {
                Buffer.BlockCopy(messageFrame, 0, bytesMessageFrames, currentOffset, messageFrame.Length);
                currentOffset += messageFrame.Length;
            }

            return bytesNumberOfFrame
                .Concat(bytesUserId)
                .Concat(bytesTokenClient)
                .Concat(bytesNetworkFrameSize)
                .Concat(bytesMessageFrames)
                .Concat(bytesMessageFrames)
                .ToArray();
        }

        private static byte[] CreateWebSocketFrame(byte[] payload)
        {
            using (var ms = new MemoryStream())
            {
                byte firstByte = 0b10000001; // FIN bit set and text frame
                ms.WriteByte(firstByte);

                if (payload.Length <= 125)
                {
                    ms.WriteByte((byte)payload.Length);
                }
                else if (payload.Length <= ushort.MaxValue)
                {
                    ms.WriteByte(126);
                    ms.WriteByte((byte)((payload.Length >> 8) & 0xFF));
                    ms.WriteByte((byte)(payload.Length & 0xFF));
                }
                else
                {
                    ms.WriteByte(127);
                    for (int i = 7; i >= 0; i--)
                    {
                        ms.WriteByte((byte)((payload.Length >> (8 * i)) & 0xFF));
                    }
                }

                ms.Write(payload, 0, payload.Length);
                return ms.ToArray();
            }
        }
    }
}
