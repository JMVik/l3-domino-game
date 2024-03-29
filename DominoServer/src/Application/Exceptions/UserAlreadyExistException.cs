namespace Application.Exceptions;

public class UserAlreadyExistException(string message) : BaseApplicationException(message);
