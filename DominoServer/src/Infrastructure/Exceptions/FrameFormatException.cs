namespace Infrastructure.Exceptions;

public class FrameFormatException : Exception
{
    public FrameFormatException(string message) : base($"FrameFormatException : {message}") { }
}
