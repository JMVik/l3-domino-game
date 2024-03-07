namespace Web.Exceptions;

public class ConverterStringEnumException : Exception
{
    public ConverterStringEnumException() : base("ConverterStringEnumException : Impossible to convert (String to Enum)") { }
}
