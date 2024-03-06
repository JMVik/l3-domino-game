namespace Web.interfaces;

public interface IMessageFrame
{
    int IdCmd { get; set; }
    int IdClient { get; set; }
    string? TokenClient { get; set; }
    int MessageSize { get; set; }
    string? Message { get; set; }

    static IMessageFrame() { }
}
