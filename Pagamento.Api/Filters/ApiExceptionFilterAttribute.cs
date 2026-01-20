using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Domain.Shared.Exceptions;

namespace Pagamento.Api.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)] 
public sealed class ApiExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        var problemDetails = CreateProblemDetails(context);

        context.Result = new ObjectResult(problemDetails)
        {
            StatusCode = problemDetails.Status
        };

        context.HttpContext.Response.StatusCode = problemDetails.Status!.Value;
        context.ExceptionHandled = true;
    }

    private static ProblemDetails CreateProblemDetails(ExceptionContext context)
    {
        return context.Exception switch
        {
            NotFoundException ex => BuildProblemDetails(
                StatusCodes.Status404NotFound,
                ex.Message,
                "NotFound"
            ),

            ValidationException ex => BuildProblemDetails(
                StatusCodes.Status400BadRequest,
                ex.Message,
                "ValidationFailure"
            ),

            DomainException ex => BuildProblemDetails(
                StatusCodes.Status400BadRequest,
                ex.Message,
                "DomainError"
            ),

            _ => BuildProblemDetails(
                StatusCodes.Status500InternalServerError,
                "Um erro ocorreu ao processar sua requisição.",
                "ServerError",
                context.Exception.Message
            )
        };
    }

    private static ProblemDetails BuildProblemDetails(
        int status,
        string title,
        string type,
        string? detail = null)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Type = type,
            Detail = detail ?? title
        };
    }
}
