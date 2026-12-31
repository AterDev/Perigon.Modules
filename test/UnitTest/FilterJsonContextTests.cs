using System.Text.Json;
using ApiService;
using AuditMod.Models.AuditFlowDtos;
using AuditMod.Models.AuditRecordDtos;
using AuditMod.Models.AuditTaskDtos;
using CMSMod.Models.ArticleCategoryDtos;
using CMSMod.Models.ArticleDtos;
using Perigon.AspNetCore.Models;
using ResourceMod.Models.ResourceDtos;
using ResourceMod.Models.UserFavoriteResourceDtos;
using ResourceMod.Models.UserResourceDtos;
using SystemMod.Models.SysRoleDtos;
using SystemMod.Models.SysUserDtos;

namespace UnitTest;

public sealed class FilterJsonContextTests
{
    [Test]
    public async Task ResourceBatch_ShouldBindIdsAndOptionalTargetsThroughGeneratedContext()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            TypeInfoResolver = ApiJsonSerializerContext.Default,
        };
        var id = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        string updateJson = $$"""{"ids":["{{id}}"],"categoryId":"{{categoryId}}"}""";
        var update = JsonSerializer.Deserialize<ResourceBatchUpdateDto>(updateJson, options)!;
        await Assert.That(update.Ids.Single()).IsEqualTo(id);
        await Assert.That(update.CategoryId).IsEqualTo(categoryId);
        await Assert.That(update.EnvironmentId).IsNull();
        string deleteJson = $$"""{"ids":["{{id}}"]}""";
        var delete = JsonSerializer.Deserialize<ResourceBatchDeleteDto>(deleteJson, options)!;
        await Assert.That(delete.Ids.Single()).IsEqualTo(id);
    }

    [Test]
    public async Task ResourceBrowse_ShouldRegisterResponseMetadata()
    {
        var context = ApiJsonSerializerContext.Default;
        await Assert.That(context.GetTypeInfo(typeof(PageList<ResourceBrowseItemDto>))).IsNotNull();
        await Assert.That(context.GetTypeInfo(typeof(ResourceBrowseOptionsDto))).IsNotNull();
    }

    [Test]
    public async Task PostFilterDtos_ShouldDeserializeInheritedPagingThroughGeneratedContext()
    {
        Type[] types =
        [
            typeof(AuditFlowFilterDto),
            typeof(AuditRecordFilterDto),
            typeof(AuditTaskFilterDto),
            typeof(ArticleCategoryFilterDto),
            typeof(ArticleFilterDto),
            typeof(ResourceFilterDto),
            typeof(ResourceBrowseFilterDto),
            typeof(UserFavoriteResourceFilterDto),
            typeof(UserResourceFilterDto),
            typeof(SysRoleFilterDto),
            typeof(SysUserFilterDto),
        ];

        JsonSerializerOptions options = new(JsonSerializerDefaults.Web)
        {
            TypeInfoResolver = ApiJsonSerializerContext.Default,
        };

        foreach (Type type in types)
        {
            var typeInfo = ApiJsonSerializerContext.Default.GetTypeInfo(type);
            await Assert.That(typeInfo).IsNotNull();
            var filter = JsonSerializer.Deserialize("{\"pageIndex\":3,\"pageSize\":55}", type, options) as FilterBase;
            await Assert.That(filter).IsNotNull();
            await Assert.That(filter!.PageIndex).IsEqualTo(3);
            await Assert.That(filter.PageSize).IsEqualTo(55);
        }
    }
}
