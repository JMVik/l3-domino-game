using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidNumberOfPlayerException : Exception
    {
        public InvalidNumberOfPlayerException(string message) : base(message) { }
    }
}
