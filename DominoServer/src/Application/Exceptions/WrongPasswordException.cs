namespace Application.Exceptions;

public class WrongPasswordException(string message) : BaseApplicationException(message);
