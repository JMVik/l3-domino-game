using Newtonsoft.Json;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.ExtensionMethods
{
    public static class StringExtensionMethods
    {
        public static string ToBase64(this string baseString)
        {
            string json = JsonConvert.SerializeObject(baseString);
            byte[] bytes = Encoding.Default.GetBytes(json);
            return Convert.ToBase64String(bytes);
        }

        public static string FromBase64(this string baseString)
        {
            byte[] bytes = Convert.FromBase64String(baseString);
            string json = Encoding.Default.GetString(bytes);
            return JsonConvert.DeserializeObject<string>(json);
        }

        public static T FromBase64ToObject<T>(this string baseString)
        {
            byte[] bytes = Convert.FromBase64String(baseString);
            string json = Encoding.Default.GetString(bytes);
            return JsonConvert.DeserializeObject<T>(json);
        }
    }
}
