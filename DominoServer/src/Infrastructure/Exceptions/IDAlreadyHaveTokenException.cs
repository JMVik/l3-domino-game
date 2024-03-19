namespace Infrastructure.Exceptions;

public class IDAlreadyHaveTokenException(string message) : Exception(message);