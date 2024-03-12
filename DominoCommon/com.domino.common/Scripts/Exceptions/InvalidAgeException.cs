using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(string message) : base($"{message}") { }
    }

}