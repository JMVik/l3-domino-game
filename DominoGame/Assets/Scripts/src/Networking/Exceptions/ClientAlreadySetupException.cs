using System;

public class ClientAlreadySetupException : Exception
{
    public ClientAlreadySetupException(string message) : base(message) { }
}
