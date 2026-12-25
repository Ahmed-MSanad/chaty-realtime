namespace chatyRealtime.Application.Dtos;

public class Response<T>
{
    public string? _message {get;}
    public string? _error {get;}
    public T? _data {get;}
    public bool _isSucceeded {get;}
    private Response(string? message, string? error, T? data, bool isSucceeded)
    {
        _message = message;
        _error = error;
        _data = data;
        _isSucceeded = isSucceeded;
    }
    public static Response<T> Success(T data, string? message) => new(message, null, data, true);
    // public static Response<T> Failure(string? error) => new(null, error, default!, false);
    public static Response<T> Failure(string? code, string? message) => new(message, code, default!, false);
}
