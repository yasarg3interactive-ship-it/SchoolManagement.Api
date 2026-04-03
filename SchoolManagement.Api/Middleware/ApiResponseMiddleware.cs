using System.Text.Json;

namespace SchoolManagement.Api.Middleware;

public class ApiResponseMiddleware
{
    private readonly RequestDelegate _next;

    public ApiResponseMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip wrapping for Swagger
        if (context.Request.Path.StartsWithSegments("/swagger"))
        {
            await _next(context);
            return;
        }

        var originalBodyStream = context.Response.Body;

        using var responseBody = new MemoryStream();
        context.Response.Body = responseBody;

        try
        {
            await _next(context);

            context.Response.Body = originalBodyStream;

            // Only wrap successful responses (2xx)
            if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                var body = await new StreamReader(responseBody).ReadToEndAsync();

                // If already wrapped or empty, return as-is
                if (string.IsNullOrEmpty(body) || body.Contains("\"success\""))
                {
                    await context.Response.WriteAsync(body);
                    return;
                }

                var wrappedResponse = new ApiResponse<object>
                {
                    Success = true,
                    StatusCode = context.Response.StatusCode,
                    Message = GetSuccessMessage(context),
                    Data = TryParseJson(body)
                };

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(wrappedResponse, options);
                await context.Response.WriteAsync(json);
            }
            else
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream);
            }
        }
        catch
        {
            context.Response.Body = originalBodyStream;
            throw;
        }
    }

    private static string GetSuccessMessage(HttpContext context)
    {
        return context.Request.Method switch
        {
            "POST" => "Created successfully",
            "PUT" => "Updated successfully",
            "DELETE" => "Deleted successfully",
            _ => "Success"
        };
    }

    private static object? TryParseJson(string body)
    {
        try
        {
            return JsonSerializer.Deserialize<object>(body);
        }
        catch
        {
            return body;
        }
    }
}

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public int StatusCode { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}
