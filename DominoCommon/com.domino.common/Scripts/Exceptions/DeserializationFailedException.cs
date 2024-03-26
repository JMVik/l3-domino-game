using System;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class DeserializationFailedException : Exception
    {
        public DeserializationFailedException(string message) : base(message)
        {
            
        }
    }
}
