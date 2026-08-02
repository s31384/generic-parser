using System.Text.Json;
using CsvHelper;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace GenericParser.Middlewares;

public class GlobalExceptionHandler : IExceptionHandler
{

    private readonly IProblemDetailsService _problemDetailsService;
    
    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception,
        CancellationToken cancellationToken)
    {
        
        
        var (statusCode, title) = exception switch
        {
            FormatException => (StatusCodes.Status400BadRequest, "Format exception"),
            JsonException => (StatusCodes.Status400BadRequest, "Bad json content"),
            CsvHelperException => (StatusCodes.Status400BadRequest, "Bad csv content"),
            _ => (StatusCodes.Status500InternalServerError, "Server error")
        };

        
        context.Response.StatusCode = statusCode;
        
        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = exception.Message,
            Instance = context.Request.Path.Value
        };
        
        problemDetails.Extensions["timeStamp"] = DateTime.UtcNow;
        
        
        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext{
            HttpContext = context,
            Exception = exception,
            ProblemDetails = problemDetails });
    }
}