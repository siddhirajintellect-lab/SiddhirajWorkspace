using System.Diagnostics;
using System.Security.Claims;
using WebAPIAuth.Helper;

namespace WebAPIAuth.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            var correlationId = Guid.NewGuid().ToString();

            context.Items["CorrelationId"] = correlationId;
            context.Response.Headers["X-Correlation-Id"] = correlationId;

            var request = context.Request;

            // Skip Swagger/OpenAPI
            if (request.Path.StartsWithSegments("/swagger") ||
                request.Path.StartsWithSegments("/openapi"))
            {
                await _next(context);
                return;
            }

            string requestBody = string.Empty;
            string responseBodyText = string.Empty;

            var originalResponseBody = context.Response.Body;

            await using var responseBody = new MemoryStream();

            try
            {
                // Large Payload
                if (request.ContentLength.HasValue &&
                    request.ContentLength.Value > 100 * 1024)
                {
                    requestBody = "[Payload Too Large]";
                }
                else
                {
                    requestBody = await Helpers.ReadRequestBody(request);

                    if (!string.IsNullOrWhiteSpace(request.ContentType) &&
                        !request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
                    {
                        requestBody = "[Non JSON Payload]";
                    }
                    else
                    {
                        requestBody = Helpers.MaskSensitiveData(requestBody);
                        requestBody = Helpers.FormatJson(requestBody);
                    }
                }

                // Replace response stream
                context.Response.Body = responseBody;

                // Continue pipeline
                await _next(context);

                // Read response
                responseBodyText = await Helpers.ReadResponseBody(context.Response);

                responseBodyText = Helpers.MaskSensitiveData(responseBodyText);
                responseBodyText = Helpers.FormatJson(responseBodyText);

                // Copy back to original stream
                responseBody.Position = 0;
                await responseBody.CopyToAsync(originalResponseBody);
            }
            finally
            {
                // Always restore original stream
                context.Response.Body = originalResponseBody;

                stopwatch.Stop();

                string? user = context.User.Identity?.IsAuthenticated == true
                    ? context.User.FindFirst(ClaimTypes.Email)?.Value
                        ?? context.User.Identity?.Name
                    : "Anonymous";

                _logger.LogInformation(
           $"""

            ====================================================================================================

            Correlation Id : {correlationId}

            Request
            --------
            Method        : {request.Method}
            Path          : {request.Path}
            Query         : {(request.QueryString.HasValue ? request.QueryString.Value : "")}
            User          : {user}
            IP Address    : {context.Connection.RemoteIpAddress}

            Request Body
            ------------
            {requestBody}

            Response
            --------
            Status Code   : {context.Response.StatusCode}
            Elapsed Time  : {stopwatch.ElapsedMilliseconds} ms

            Response Body
            -------------
            {responseBodyText}

            ====================================================================================================

            """);
            }
        }
    }
}