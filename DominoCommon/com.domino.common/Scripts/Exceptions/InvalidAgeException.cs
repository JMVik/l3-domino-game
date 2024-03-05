using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace DominoCommon.com.domino.common.Scripts.Exceptions
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException() : base("InvalidAgeException : The age must be greater than 0") { }
    }

}