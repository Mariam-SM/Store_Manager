using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace StoreManager.OpenApi;

/// <summary>
/// Marks OpenAPI operations that require authentication so clients (e.g. Scalar) attach the Bearer token.
/// Skips endpoints with [AllowAnonymous] or without any [Authorize] metadata.
/// </summary>
internal sealed class BearerAuthOperationTransformer : IOpenApiOperationTransformer
{
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        var metadata = context.Description.ActionDescriptor.EndpointMetadata;

        if (metadata.OfType<AllowAnonymousAttribute>().Any())
        {
            // OpenAPI: optional auth for this operation (avoids inheriting a global security requirement later).
            operation.Security = [new OpenApiSecurityRequirement()];
            return Task.CompletedTask;
        }

        if (!metadata.OfType<IAuthorizeData>().Any())
            return Task.CompletedTask;

        if (context.Document is null)
            return Task.CompletedTask;

        operation.Security ??= new List<OpenApiSecurityRequirement>();
        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", context.Document)] = []
        });

        return Task.CompletedTask;
    }
}
