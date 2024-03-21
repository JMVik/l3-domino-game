using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidCardDistributionException : Exception
    {
        public InvalidCardDistributionException(string message) : base(message) { }
    }
}