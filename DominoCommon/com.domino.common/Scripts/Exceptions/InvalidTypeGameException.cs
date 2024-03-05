using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidTypeGameException : Exception
    {
        public InvalidTypeGameException() : base("InvalidTypeGameException : The type of the selected game is unknown") { }
    }
}
