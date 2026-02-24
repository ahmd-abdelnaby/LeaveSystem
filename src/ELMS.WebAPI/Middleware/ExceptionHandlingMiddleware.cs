using ELMS.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace ELMS.WebAPI.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var code = HttpStatusCode.InternalServerError;
        var result = string.Empty;

        switch (exception)
        {
            case ValidationException validationEx:
                code = HttpStatusCode.BadRequest;
                var errors = validationEx.Errors
                    .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
                    .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
                
                result = JsonSerializer.Serialize(new ValidationProblemDetails(errors)
                {
                    Status = (int)code,
                    Title = "One or more validation errors occurred."
                });
                break;
            case DomainException domainEx:
                code = HttpStatusCode.BadRequest;
                result = JsonSerializer.Serialize(new ProblemDetails
                {
                    Status = (int)code,
                    Title = "Domain Rule Violation",
                    Detail = domainEx.Message
                });
                break;
            case KeyNotFoundException:
                code = HttpStatusCode.NotFound;
                break;
            default:
                _logger.LogError(exception, "An unhandled exception occurred.");
                result = JsonSerializer.Serialize(new ProblemDetails
                {
                    Status = (int)code,
                    Title = "Internal Server Error",
                    Detail = "An unexpected error occurred. Please contact support."
                });
                break;
        }

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)code;

        return context.Response.WriteAsync(result);
    }
}
