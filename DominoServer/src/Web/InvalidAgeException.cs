using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class InvalidAgeException : Exception
{
    public InvalidAgeException()
    {
    }

    //call the Exception class constructor with the given message
    public InvalidAgeException(string message) : base(message) { }

}

