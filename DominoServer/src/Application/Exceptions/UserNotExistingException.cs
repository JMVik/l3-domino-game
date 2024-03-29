namespace Application.Exceptions;

public class UserNotExistingException(string message) : BaseApplicationException(message);
