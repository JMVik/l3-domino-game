namespace Application.Exceptions;

public class ClientAlreadyLoggedInException(string message) : BaseApplicationException(message);
