using Microsoft.AspNetCore.Http;
using System.Text.Json;

public class UpdateStatusCodeMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var originalBody = context.Response.Body;

        using var memStream = new MemoryStream();
        context.Response.Body = memStream;

        await next(context);

        memStream.Position = 0;
        var bodyText = await new StreamReader(memStream).ReadToEndAsync();

        if (!string.IsNullOrEmpty(bodyText))
        {
            try
            {
                var doc = JsonDocument.Parse(bodyText);
                if (doc.RootElement.TryGetProperty("isSuccess", out var isSuccess)
                    && !isSuccess.GetBoolean()
                    && doc.RootElement.TryGetProperty("statusCode", out var statusCode))
                {
                    context.Response.StatusCode = statusCode.GetInt32();
                }
            }
            catch { }
        }

        memStream.Position = 0;
        context.Response.Body = originalBody;
        await memStream.CopyToAsync(originalBody);
    }
}