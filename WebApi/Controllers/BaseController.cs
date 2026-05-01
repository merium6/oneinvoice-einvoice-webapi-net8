using Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BaseController : ControllerBase
{
    protected IActionResult HandleResult(Result result, int successStatusCode = StatusCodes.Status200OK)
    {
        // 🔹 If Result Contains a JWT Token, Add it to Response Headers
        if (result is Result<string> tokenResult && tokenResult.Value.StartsWith("eyJ")) // JWT starts with "eyJ"
        {
            Response.Headers.Append("Authorization", $"{tokenResult.Value}");
            return StatusCode(successStatusCode); // ✅ Return 200 OK with No Body
        }

        string message = !string.IsNullOrEmpty(result.Message)
            ? result.Message
            : result is Result<int> intResult && !string.IsNullOrEmpty(intResult.Message)
                ? intResult.Message
                : result is Result<Guid> guidResult && !string.IsNullOrEmpty(guidResult.Message)
                    ? guidResult.Message
                    : "Operation completed successfully."; // Default fallback message

        object? data = result is Result<object> objectResult && objectResult.Value != null
    ? objectResult.Value
    : result.GetType().GetProperty("Value")?.GetValue(result);

        return result.IsSuccess
            ? StatusCode(successStatusCode, new { success = true, message, data })
            : HandleError(result);
    }

    protected IActionResult HandleResult<T>(Result<T> result, int successStatusCode = StatusCodes.Status200OK)
    {
        if (!result.IsSuccess)
        {
            return HandleError(result); // ✅ Handle failure cases properly
        }

        // 🔹 If Result is a string and contains a JWT Token, add it to Response Headers
        if (result.Value is string stringValue && stringValue.StartsWith("eyJ")) // JWT starts with "eyJ"
        {
            Response.Headers.Append("Authorization", $"{stringValue}");
            return StatusCode(successStatusCode); // ✅ Return 200 OK with No Body
        }

        // ✅ Handle success with proper data response
        return StatusCode(successStatusCode, new { success = true, message = result.Message, data = result.Value });
    }

    //protected IActionResult HandleResult<T>(Result<T> result, int successStatusCode = StatusCodes.Status200OK)
    //{
    //    // 🔹 If Result Contains a JWT Token, Add it to Response Headers
    //    if (result is Result<string> tokenResult && tokenResult.Value.StartsWith("eyJ")) // JWT starts with "eyJ"
    //    {
    //        Response.Headers.Append("Authorization", $"{tokenResult.Value}");
    //        return StatusCode(successStatusCode); // ✅ Return 200 OK with No Body
    //    }
    //    return result.IsSuccess
    //        ? StatusCode(successStatusCode, new { success = true, message = result.Message, data = result.Value })
    //        : HandleError(result);
    //}

    /// <summary>
    /// Returns a properly formatted JSON success response with a configurable status code.
    /// </summary>
    protected IActionResult Success(object? data, string message = "Operation successful.", int statusCode = StatusCodes.Status200OK)
    {
        var response = new
        {
            success = true,
            message,
            data
        };

        return statusCode == StatusCodes.Status201Created
            ? Created(string.Empty, response)
            : Ok(response);
    }

    /// <summary>
    /// Handles errors and returns a proper JSON response.
    /// </summary>
    protected IActionResult HandleError(Result result)
    {
        var errorsValidation = ExtractErrors(result);
        var errorResponse = new
        {
            success = false,
            message = result.Message ?? "An error occurred.", // Ensuring message is always there
            data = (object?)null, // Maintaining consistent structure
            error = new
            {
                code = result.Error.Code,
                message = result.Error.Message,
                //errors = ((ValidationResult)result).Errors // Assuming result.Errors is a list of error messages
                //errors = result is ValidationResult validationResult ? validationResult.Errors : null // Check before casting
                errors = errorsValidation
            }
            
        };

        return result.Error.Code switch
        {
            "Menu.NotFound" => NotFound(errorResponse),
            _ => BadRequest(errorResponse)
        };
    }
    private object? ExtractErrors(object result)
    {
        if (result == null) return null;

        // 1️⃣ Check if result is a FluentValidation ValidationResult
        if (result is FluentValidation.Results.ValidationResult fluentValidationResult)
        {
            return fluentValidationResult.Errors.Select(e => e.ErrorMessage).ToList();
        }

        // 2️⃣ Check if result is a generic Domain.Shared.ValidationResult<T>
        var resultType = result.GetType();
        if (resultType.IsGenericType && resultType.GetGenericTypeDefinition() == typeof(Domain.Shared.ValidationResult<>))
        {
            var errorsProperty = resultType.GetProperty("Errors");
            if (errorsProperty != null)
            {
                return errorsProperty.GetValue(result);
            }
        }

        // 3️⃣ Check if result has an Errors property and return its value
        var errorsField = resultType.GetProperty("Errors");
        return errorsField != null ? errorsField.GetValue(result) : null;
    }

}
