using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using SalasUnasp.Application.Contracts.Common;

namespace SalasUnasp.Api.Controllers;

internal static class ControllerExtensions
{
    public static IActionResult ToActionResult<T>(this AppResult<T> result, Func<T, IActionResult>? onSuccess = null)
    {
        if (result.Status == ResultStatus.Success)
            return onSuccess is null ? new OkObjectResult(result.Value) : onSuccess(result.Value!);

        var body = new { message = result.Message };
        return result.Status switch
        {
            ResultStatus.Invalid => new BadRequestObjectResult(body),
            ResultStatus.Unauthorized => new UnauthorizedResult(),
            ResultStatus.Forbidden => new ForbidResult(),
            ResultStatus.NotFound => new NotFoundObjectResult(body),
            ResultStatus.Conflict => new ConflictObjectResult(body),
            _ => new ObjectResult(new ProblemDetails
            {
                Detail = result.Message,
                Status = StatusCodes.Status500InternalServerError
            })
            { StatusCode = StatusCodes.Status500InternalServerError }
        };
    }

    public static int GetUserId(this ClaimsPrincipal principal) =>
        int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
