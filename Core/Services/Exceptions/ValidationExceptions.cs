namespace Services.Exceptions;

public class ValidationExceptions : Exception
{
    public IEnumerable<string> Errors { get; set; } = [];
    public ValidationExceptions(IEnumerable<string> errors) : base("Validation Errors")
    {
        Errors = errors;
    }
}
