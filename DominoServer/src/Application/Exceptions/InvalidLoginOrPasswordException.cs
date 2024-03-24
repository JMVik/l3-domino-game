namespace Application.Exceptions;

public class InvalidLoginOrPasswordException(string message) : Exception(message);
