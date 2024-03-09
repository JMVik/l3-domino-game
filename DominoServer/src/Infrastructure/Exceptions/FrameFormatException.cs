namespace Infrastructure.Exceptions;

public class FrameFormatException : Exception
{
    public FrameFormatException() : base("FrameFormatException : The frame format is unknown") { }
}
