namespace chatyRealtime.Application.GlobalExceptions;

public class ValidationException : Exception
{
    public Dictionary<string, string[]> Errors { get; }
    public ValidationException(Dictionary<string, string[]> errors) : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
    public ValidationException(IEnumerable<string> errors): this(new Dictionary<string, string[]>{["General"] = errors.ToArray()})
    {
    }
}
