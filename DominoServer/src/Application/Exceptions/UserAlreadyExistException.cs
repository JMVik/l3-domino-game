namespace Application.Exceptions;

public class UserAlreadyExistException(string message) : Exception(message);
