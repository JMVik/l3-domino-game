using DominoCommon.com.domino.common.Scripts.Exceptions;

using Newtonsoft.Json;

namespace DominoCommon.com.domino.common.Scripts.ExtensionMethods
{
    public static class StringExtensionMethods
    {
        public static T FromJsonToObject<T>(this string message)
        {
            T obj = JsonConvert.DeserializeObject<T>(message);
            return obj == null ? throw new DeserializationFailedException($"Failed to deserialize to {typeof(T)}") : obj;
        }
    }
}
