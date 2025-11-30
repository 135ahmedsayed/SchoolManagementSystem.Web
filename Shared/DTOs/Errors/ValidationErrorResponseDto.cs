namespace Shared.DTOs.Errors;
public class ValidationErrorResponseDto
{
#nullable disable
    public int StatusCode { get; set; }
    public string ErrorMessage { get; set; }
    public IEnumerable<ValidationErrors> Errors { get; set; } = [];
}

public class ValidationErrors
{
    public string FieldName { get; set; }
    public IEnumerable<string> Errors { get; set; } = [];
}