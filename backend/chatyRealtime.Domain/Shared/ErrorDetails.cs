
namespace chatyRealtime.Domain.Shared;

public class ErrorDetails
{
    public int StatusCode { get; set; }

    public string Code { get; set; } = string.Empty;

    public string ErrorMessage { get; set; } = string.Empty;

    public Dictionary<string, string[]>? Errors { get; set; }
}
