using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    internal class InvalidNumberOfPlayerException : Exception
    {
        public InvalidNumberOfPlayerException():base("Number of player invalid.") { }
    }
}
