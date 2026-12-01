using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Ticketmaster.BuildingBlocks.ApiResponse;

namespace Ticketmaster.BuildingBlocks.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        public const string TraceIdHeader = "X-Trace-Id";

        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
            context.Response.Headers[TraceIdHeader] = traceId;

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UNHANDLED_EXCEPTION {Method} {Path} trace={TraceId}",
                    context.Request.Method, context.Request.Path, traceId);

                if (context.Response.HasStarted)
                    throw;

                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new ApiResponse<object>
                {
                    IsSuccess = false,
                    Code = "UNEXPECTED_ERROR",
                    Message = "An unexpected error occurred.",
                    Data = null
                };

                await context.Response.WriteAsync(EnvelopeJson.Serialize(response));
            }
        }
    }
}
