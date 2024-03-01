using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    internal class InvalidRankException:Exception
    {
        public InvalidRankException():base("The given rank is invalid") { }
    }
}
