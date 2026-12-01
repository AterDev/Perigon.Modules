using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ApiService.OpenApi;
using Perigon.AspNetCore.Models;
using SystemMod.Models.SysUserDtos;

namespace UnitTest;

public sealed class OpenApiSchemaNamesTests
{
    [Test]
    public async Task ReferenceIds_UseFullClrNamesAndKeepPrimitivesInline()
    {
        JsonSerializerOptions options = new()
        {
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };
        Type userType = typeof(SysUserItemDto);
        Type pageType = typeof(PageList<SysUserItemDto>);

        string? userId = OpenApiSchemaNames.CreateReferenceId(options.GetTypeInfo(userType));
        string? pageId = OpenApiSchemaNames.CreateReferenceId(options.GetTypeInfo(pageType));
        string? primitiveId = OpenApiSchemaNames.CreateReferenceId(options.GetTypeInfo(typeof(string)));

        await Assert.That(userId).IsEqualTo(userType.FullName);
        await Assert.That(pageId).IsEqualTo(pageType.FullName);
        await Assert.That(primitiveId).IsNull();
        await Assert.That(OpenApiSchemaNames.CreateReferenceId(options.GetTypeInfo(typeof(int?)))).IsNull();
    }
}
