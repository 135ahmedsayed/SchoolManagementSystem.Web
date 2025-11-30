using Microsoft.AspNetCore.Mvc;
using Shared.DTOs.Errors;

namespace SchoolSystem.Web.Factories;

public class ApiResponseFactory
{
    public static IActionResult CustomValidationErrorResponse(ActionContext actionContext)
    {
        //modelstate (key = field , list<string> errors )
        //get Ienumerable of errors from ModelState
        var errors = actionContext.ModelState
            .Where(error => error.Value?.Errors.Any() == true)
            .Select(error => new ValidationErrors()
            {
                FieldName = error.Key,
                Errors = error.Value?.Errors.Select(e => e.ErrorMessage)?? new List<string>()
            });
        var ErrorResponse = new ValidationErrorResponseDto()
        {
            Errors = errors,
            StatusCode = StatusCodes.Status400BadRequest,
            ErrorMessage = "One or more validation errors occurred."
        };
        return new BadRequestObjectResult(ErrorResponse);
    }
}
