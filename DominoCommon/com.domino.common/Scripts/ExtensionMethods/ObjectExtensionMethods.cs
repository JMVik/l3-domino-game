using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace DominoCommon.com.domino.common.Scripts.ExtensionMethods
{
    public static class ObjectExtensionMethods
    {
        public static string ToBase64(this object obj)
        {
            using (var memoryStream = new MemoryStream())
            {
                new BinaryFormatter().Serialize(memoryStream, obj);
                return Convert.ToBase64String(memoryStream.ToArray());
            }
        }
    }
}
