using chatyRealtime.Domain.Shared;
using Microsoft.AspNetCore.Mvc;

namespace chatyRealtime.API.Factories;

public class ApiResponseFactory
{
    public static ActionResult CustomValidationErrorResponse(ActionContext actionContext)
    {
        var errors = actionContext.ModelState
        .Where(entry => entry.Value.Errors.Any())
        .ToDictionary(
            entry => entry.Key,
            entry => entry.Value!.Errors.Select(error => error.ErrorMessage).ToArray()
        );
        ErrorDetails validationErrorResponse = new ErrorDetails
        {
            StatusCode = StatusCodes.Status400BadRequest,
            Code = "VALIDATION_ERROR",
            ErrorMessage = "One or more validation errors occurred.",
            Errors = errors
        };
        return new BadRequestObjectResult(validationErrorResponse);
    }
}
