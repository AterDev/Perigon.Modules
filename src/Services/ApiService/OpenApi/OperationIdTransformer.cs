using System.Reflection;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace ApiService.OpenApi;

/// <summary>
/// Assigns a readable operation ID to unnamed Minimal API operations.
/// </summary>
public sealed class OperationIdTransformer : IOpenApiOperationTransformer
{
    /// <inheritdoc />
    public Task TransformAsync(
        OpenApiOperation operation,
        OpenApiOperationTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(operation.OperationId))
        {
            return Task.CompletedTask;
        }

        var metadata = context.Description.ActionDescriptor.EndpointMetadata;
        string? tag = metadata.OfType<ITagsMetadata>()
            .LastOrDefault()?.Tags.FirstOrDefault(static value => !string.IsNullOrWhiteSpace(value));
        MethodInfo? method = metadata.OfType<MethodInfo>().FirstOrDefault();
        if (string.IsNullOrWhiteSpace(tag) || method is null)
        {
            return Task.CompletedTask;
        }

        string methodName = method.Name.EndsWith("Async", StringComparison.Ordinal)
            ? method.Name[..^"Async".Length]
            : method.Name;
        operation.OperationId = $"{tag}_{methodName}";
        return Task.CompletedTask;
    }
}
