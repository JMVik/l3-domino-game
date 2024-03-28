namespace Application.Exceptions;

public class ClientAlreadyLoggedInException(string message) : Exception(message);
