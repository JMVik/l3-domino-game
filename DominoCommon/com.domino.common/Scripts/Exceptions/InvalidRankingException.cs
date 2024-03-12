using System;
using System.Collections.Generic;
using System.Text;

namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidRankingException:Exception
    {
        public InvalidRankingException():base("InvalidRankingException : The given rank is invalid") { } //passer le message en parametre
    }
}
