using System;

using DominoCommon.com.domino.common.Scripts.ExtensionMethods;

namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public static class MessageFormat
    {
        public static string EncodeIdAndTokenInMessage(int id, Guid token)
        {
            return $"{id}:{token}".ToJson();
        }

        public static Tuple<int, Guid> DecodeIdAndTokenFromMessage(string message)
        {
            string msg = message.FromJsonToObject<string>();

            string[] splits = msg.Split(':');
            int id = int.Parse(splits[0]);
            Guid token = Guid.Parse(splits[1]);
            return new Tuple<int, Guid>(id, token);
        }
    }
}
