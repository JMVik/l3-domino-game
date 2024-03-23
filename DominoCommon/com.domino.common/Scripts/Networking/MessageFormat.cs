using System;

namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public static class MessageFormat
    {
        public static string EncodeIdAndTokenInMessage(int id, Guid token)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes($"{id}:{token}");
            return Convert.ToBase64String(bytes);
        }

        public static Tuple<int, Guid> DecodeIdAndTokenFromMessage(string message)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(message);
            string msg = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);

            string[] splits = msg.Split(':');
            int id = int.Parse(splits[0]);
            Guid token = Guid.Parse(splits[1]);
            return new Tuple<int, Guid>(id, token);
        }
    }
}
