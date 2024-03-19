namespace Infrastructure.Exceptions;

public class PlayerIdAlreadyHaveTokenException(string message) : Exception(message);