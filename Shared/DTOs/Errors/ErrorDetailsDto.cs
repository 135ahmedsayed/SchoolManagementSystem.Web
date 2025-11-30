using System.Text.Json;

namespace Shared.DTOs.Errors;

public class ErrorDetailsDto
{
    public int StatusCode { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public IEnumerable<string>? Errors { get; set; } 

    public override string ToString()
    => JsonSerializer.Serialize(this);
}
