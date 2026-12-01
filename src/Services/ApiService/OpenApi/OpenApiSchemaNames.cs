using System.Text.Json.Serialization.Metadata;
using Microsoft.AspNetCore.OpenApi;

namespace ApiService.OpenApi;

/// <summary>
/// Uses complete CLR type names for referenced OpenAPI schemas.
/// </summary>
public static class OpenApiSchemaNames
{
    /// <summary>
    /// Keeps inline schemas inline and retains generic type arguments in component names.
    /// </summary>
    public static string? CreateReferenceId(JsonTypeInfo typeInfo)
    {
        if (Nullable.GetUnderlyingType(typeInfo.Type) is not null)
        {
            return null;
        }

        string? defaultId = OpenApiOptions.CreateDefaultSchemaReferenceId(typeInfo);
        return defaultId is null ? null : typeInfo.Type.FullName?.Replace('+', '.') ?? defaultId;
    }
}
