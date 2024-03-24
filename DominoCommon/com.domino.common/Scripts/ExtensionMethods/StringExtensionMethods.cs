using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace DominoCommon.com.domino.common.Scripts.ExtensionMethods
{
    public static class StringExtensionMethods
    {
        public static string ToBase64(this string baseString)
        {
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(baseString);
            return Convert.ToBase64String(bytes);
        }

        public static string FromBase64(this string baseString)
        {
            byte[] base64EncodedBytes = Convert.FromBase64String(baseString);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        public static T FromBase64ToObject<T>(this string baseString)
        {
            byte[] bytes = Convert.FromBase64String(baseString);
            using (MemoryStream memoryStream = new MemoryStream(bytes, 0, bytes.Length))
            {
                memoryStream.Write(bytes, 0, bytes.Length);
                memoryStream.Position = 0;
                return (T)new BinaryFormatter().Deserialize(memoryStream);
            }
        }
    }
}
