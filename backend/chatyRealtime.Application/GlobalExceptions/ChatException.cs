namespace chatyRealtime.Application.GlobalExceptions;

public class ChatException(string code, string message) : Exception(message)
{
    public string Code { get; } = code;
}
