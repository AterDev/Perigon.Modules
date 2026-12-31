using ApiTest.Data;
using Entity.ResourceMod;
using Microsoft.AspNetCore.Mvc;
using ResourceMod.Models.ResCategoryDtos;
using ResourceMod.Models.ResDefinitionDtos;
using ResourceMod.Models.ResDefinitionPropertyDtos;
using ResourceMod.Models.ResEnvironmentDtos;
using ResourceMod.Models.ResGroupDtos;
using ResourceMod.Models.ResPermissionDtos;
using ResourceMod.Models.ResTagDtos;
using ResourceMod.Models.ResourceDtos;
using ResourceMod.Models.UserFavoriteResourceDtos;
using ResourceMod.Models.UserResourceDtos;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using SystemMod.Models.SysRoleDtos;

namespace ApiTest;

public class ResourceModApiTests
{
    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceModuleInitialization_ShouldCreateDefaultConfiguration(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;

        List<ResEnvironment> environments = await GetAsync<List<ResEnvironment>>(
            client,
            "/api/ResourceConfiguration/environments",
            HttpStatusCode.OK);
        foreach ((string name, string color, string icon) in new[]
        {
            ("Development", "#4caf50", "code"),
            ("Test", "#2196f3", "science"),
            ("Production", "#f44336", "public")
        })
        {
            ResEnvironment environment = environments.Single(item => item.Name == name);
            await Assert.That(environment.Color).IsEqualTo(color);
            await Assert.That(environment.Icon).IsEqualTo(icon);
        }

        List<ResTag> tags = await GetAsync<List<ResTag>>(
            client,
            "/api/ResourceConfiguration/tags",
            HttpStatusCode.OK);
        foreach ((string name, string color, string icon) in new[]
        {
            ("Mac", "#9e9e9e", "desktop_mac"),
            ("Linux", "#ff9800", "terminal"),
            ("Windows", "#673ab7", "desktop_windows")
        })
        {
            ResTag tag = tags.Single(item => item.Name == name);
            await Assert.That(tag.Color).IsEqualTo(color);
            await Assert.That(tag.Icon).IsEqualTo(icon);
        }

        List<ResCategory> categories = await GetAsync<List<ResCategory>>(
            client,
            "/api/ResourceConfiguration/categories",
            HttpStatusCode.OK);
        await Assert.That(categories.Single(item => item.CatalogCode == "Default").Icon)
            .IsEqualTo("category");

        List<ResDefinitionPropertyItemDto> properties = await GetAsync<List<ResDefinitionPropertyItemDto>>(
            client,
            "/api/ResourceConfiguration/properties",
            HttpStatusCode.OK);
        Dictionary<string, ResValueType> expectedProperties = new()
        {
            ["Url"] = ResValueType.Uri,
            ["描述"] = ResValueType.String,
            ["IP"] = ResValueType.IPAddress,
            ["Port"] = ResValueType.Number,
            ["用户名"] = ResValueType.String,
            ["密码"] = ResValueType.String,
            ["密钥"] = ResValueType.String,
            ["APIKey"] = ResValueType.String,
            ["Token"] = ResValueType.String,
            ["AppId"] = ResValueType.String,
            ["AppSecret"] = ResValueType.String,
            ["IconUrl"] = ResValueType.Uri
        };
        foreach ((string name, ResValueType valueType) in expectedProperties)
        {
            ResDefinitionPropertyItemDto property = properties.Single(item => item.Name == name);
            await Assert.That(property.ValueType).IsEqualTo(valueType);
            await Assert.That(property.IsRequired).IsFalse();
        }

        List<ResDefinitionItemDto> definitions = await GetAsync<List<ResDefinitionItemDto>>(
            client,
            "/api/ResourceConfiguration/definitions",
            HttpStatusCode.OK);
        foreach ((string name, string icon, string[] propertyNames) in new[]
        {
            ("网站", "web", new[] { "Url", "IconUrl", "描述", "用户名", "密码" }),
            ("服务器", "dns", new[] { "IP", "Port", "用户名", "密码" }),
            ("数据库", "database", new[] { "IP", "Url", "Port", "用户名", "密码" })
        })
        {
            ResDefinitionItemDto definition = definitions.Single(item => item.Name == name);
            await Assert.That(definition.Icon).IsEqualTo(icon);
            await Assert.That(definition.Properties.OrderBy(item => item.Sort).Select(item => item.Name))
                .IsEquivalentTo(propertyNames);
        }
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task PropertyApi_ShouldReusePropertiesAndProtectReferencedDeletes(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        string suffix = Guid.NewGuid().ToString("N");
        ResDefinitionPropertyItemDto property = await PostAsync<ResDefinitionPropertyItemDto>(
            client,
            "/api/ResourceConfiguration/properties",
            new ResDefinitionPropertyAddDto
            {
                Name = $"Shared-{suffix}",
                ValueType = ResValueType.String,
                MaxLength = 100
            },
            HttpStatusCode.OK);

        ResDefinitionItemDto first = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            new ResDefinitionAddDto
            {
                Name = $"First-{suffix}",
                Properties =
                [
                    new ResDefinitionPropertyDto
                    {
                        Id = property.Id,
                        Name = property.Name,
                        ValueType = property.ValueType,
                        IsRequired = property.IsRequired,
                        MaxLength = property.MaxLength,
                        Sort = 0
                    }
                ]
            },
            HttpStatusCode.OK);
        ResDefinitionItemDto second = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            new ResDefinitionAddDto
            {
                Name = $"Second-{suffix}",
                Properties =
                [
                    new ResDefinitionPropertyDto
                    {
                        Id = property.Id,
                        Name = property.Name,
                        ValueType = property.ValueType,
                        IsRequired = property.IsRequired,
                        MaxLength = property.MaxLength,
                        Sort = 0
                    }
                ]
            },
            HttpStatusCode.OK);

        List<ResDefinitionPropertyItemDto> listed = await GetAsync<List<ResDefinitionPropertyItemDto>>(
            client,
            $"/api/ResourceConfiguration/properties?name=Shared-{suffix}",
            HttpStatusCode.OK);
        await Assert.That(listed.Select(item => item.Id)).IsEquivalentTo([property.Id]);

        property = await PutAsync<ResDefinitionPropertyItemDto>(
            client,
            $"/api/ResourceConfiguration/properties/{property.Id}",
            new ResDefinitionPropertyUpdateDto
            {
                Name = $"Shared-Updated-{suffix}",
                ValueType = property.ValueType,
                IsRequired = property.IsRequired,
                MaxLength = property.MaxLength
            },
            HttpStatusCode.OK);
        await Assert.That(property.Name).IsEqualTo($"Shared-Updated-{suffix}");

        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/properties/{property.Id}",
            HttpStatusCode.Conflict);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/definitions/{first.Id}",
            HttpStatusCode.OK);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/properties/{property.Id}",
            HttpStatusCode.Conflict);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/definitions/{second.Id}",
            HttpStatusCode.OK);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/properties/{property.Id}",
            HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task PropertyAndDefinitionNames_ShouldRejectSpecialCharactersAndKeepCaseSensitiveUniqueness(
        TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        string suffix = Guid.NewGuid().ToString("N");

        HttpResponseMessage invalidProperty = await client.PostAsJsonAsync(
            "/api/ResourceConfiguration/properties",
            new ResDefinitionPropertyAddDto { Name = $"Invalid/{suffix}" });
        await Assert.That(invalidProperty.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);

        ResDefinitionPropertyItemDto property = await PostAsync<ResDefinitionPropertyItemDto>(
            client,
            "/api/ResourceConfiguration/properties",
            new ResDefinitionPropertyAddDto { Name = $"Case-{suffix}" },
            HttpStatusCode.OK);

        HttpResponseMessage duplicateProperty = await client.PostAsJsonAsync(
            "/api/ResourceConfiguration/properties",
            new ResDefinitionPropertyAddDto { Name = $"Case-{suffix}" });
        await Assert.That(duplicateProperty.StatusCode).IsEqualTo(HttpStatusCode.Conflict);

        ResDefinitionPropertyItemDto caseVariant = await PostAsync<ResDefinitionPropertyItemDto>(
            client,
            "/api/ResourceConfiguration/properties",
            new ResDefinitionPropertyAddDto { Name = $"case-{suffix}" },
            HttpStatusCode.OK);
        await Assert.That(caseVariant.Id).IsNotEqualTo(property.Id);

        HttpResponseMessage invalidDefinition = await client.PostAsJsonAsync(
            "/api/ResourceConfiguration/definitions",
            new ResDefinitionAddDto { Name = $"Invalid/{suffix}" });
        await Assert.That(invalidDefinition.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);

        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/properties/{property.Id}",
            HttpStatusCode.OK);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/properties/{caseVariant.Id}",
            HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceValues_ShouldAllowSpecialCharacters(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);
        List<ResourceValueDto> values = fixture.Values
            .Select(value =>
            {
                Guid labelId = fixture.Definition.Properties.Single(property => property.Name == "Label").Id;
                return value.DefinitionPropertyId == labelId
                    ? new ResourceValueDto { DefinitionPropertyId = value.DefinitionPropertyId, Value = "server@host#1" }
                    : value;
            })
            .ToList();

        ResourceCreatedDto created = await PostAsync<ResourceCreatedDto>(
            client,
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "Special-character-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = fixture.Definition.Id,
                Values = values
            },
            HttpStatusCode.Created);

        ResourceDetailDto detail = await GetAsync<ResourceDetailDto>(
            client,
            $"/api/Resource/{created.Id}",
            HttpStatusCode.OK);
        await Assert.That(detail.Values.Any(value => value.Value == "server@host#1")).IsTrue();
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceValues_ShouldAllowEmptyOptionalValuesAndIdentifyInvalidProperty(
        TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);
        string suffix = Guid.NewGuid().ToString("N");
        ResDefinitionItemDto definition = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            new ResDefinitionAddDto
            {
                Name = $"Optional-{suffix}",
                Properties =
                [
                    new()
                    {
                        Name = $"Name-{suffix}",
                        ValueType = ResValueType.String,
                        IsRequired = true,
                        MaxLength = 60,
                        Sort = 0
                    },
                    new()
                    {
                        Name = $"OptionalIp-{suffix}",
                        ValueType = ResValueType.IPAddress,
                        IsRequired = false,
                        MaxLength = 40,
                        Sort = 1
                    }
                ]
            },
            HttpStatusCode.OK);
        ResDefinitionPropertyItemDto required = definition.Properties.Single(property => property.Name.StartsWith("Name-"));
        ResDefinitionPropertyItemDto optional = definition.Properties.Single(property => property.Name.StartsWith("OptionalIp-"));

        HttpResponseMessage optionalEmpty = await client.PostAsJsonAsync(
            "/api/Resource",
            new ResourceAddDto
            {
                Name = $"Optional-resource-{suffix}",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = definition.Id,
                Values =
                [
                    new ResourceValueDto { DefinitionPropertyId = required.Id, Value = "server" },
                    new ResourceValueDto { DefinitionPropertyId = optional.Id, Value = string.Empty }
                ]
            });
        if (optionalEmpty.StatusCode != HttpStatusCode.Created)
        {
            string error = await optionalEmpty.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Optional empty resource returned {(int)optionalEmpty.StatusCode}: {error}");
        }
        ResourceCreatedDto created = await optionalEmpty.Content.ReadFromJsonAsync<ResourceCreatedDto>()
            ?? throw new InvalidOperationException("Created resource response was empty.");

        ResourceDetailDto detail = await GetAsync<ResourceDetailDto>(
            client,
            $"/api/Resource/{created.Id}",
            HttpStatusCode.OK);
        await Assert.That(detail.Values.Select(value => value.DefinitionPropertyId))
            .IsEquivalentTo([required.Id]);

        HttpResponseMessage invalid = await client.PostAsJsonAsync(
            "/api/Resource",
            new ResourceAddDto
            {
                Name = $"Invalid-resource-{suffix}",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = definition.Id,
                Values =
                [
                    new ResourceValueDto { DefinitionPropertyId = required.Id, Value = "server" },
                    new ResourceValueDto { DefinitionPropertyId = optional.Id, Value = "not-an-ip" }
                ]
            });
        await Assert.That(invalid.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        var problem = await invalid.Content.ReadFromJsonAsync<ProblemDetails>()
            ?? throw new InvalidOperationException("Invalid resource response was empty.");
        await Assert.That(problem.Detail)
            .Contains(optional.Name);

        await DeleteAsync(client, $"/api/Resource/{created.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/definitions/{definition.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ConfigurationApis_ShouldMaintainNavigationData(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        string suffix = Guid.NewGuid().ToString("N");

        ResEnvironment environment = await PostAsync<ResEnvironment>(
            client,
            "/api/ResourceConfiguration/environments",
            new ResEnvironmentAddDto { Name = $"Environment-{suffix}", Color = "#123456" },
            HttpStatusCode.OK);
        ResCategory category = await PostAsync<ResCategory>(
            client,
            "/api/ResourceConfiguration/categories",
            new ResCategoryAddDto
            {
                Name = $"Category-{suffix}",
                CatalogCode = $"catalog-{suffix}",
                Color = "#654321"
            },
            HttpStatusCode.OK);
        ResGroup group = await PostAsync<ResGroup>(
            client,
            "/api/ResourceConfiguration/groups",
            new ResGroupAddDto
            {
                Name = $"Group-{suffix}",
                CategoryId = category.Id,
                Color = "#abcdef"
            },
            HttpStatusCode.OK);
        ResTag tag = await PostAsync<ResTag>(
            client,
            "/api/ResourceConfiguration/tags",
            new ResTagAddDto { Name = $"Tag-{suffix}", Color = "#fedcba" },
            HttpStatusCode.OK);

        ResDefinitionItemDto definition = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            DefinitionInput(suffix),
            HttpStatusCode.OK);

        List<ResEnvironment> environments = await GetAsync<List<ResEnvironment>>(
            client,
            "/api/ResourceConfiguration/environments",
            HttpStatusCode.OK);
        await Assert.That(environments.Any(item => item.Id == environment.Id)).IsTrue();
        List<ResCategory> categories = await GetAsync<List<ResCategory>>(
            client,
            "/api/ResourceConfiguration/categories",
            HttpStatusCode.OK);
        await Assert.That(categories.Any(item => item.Id == category.Id)).IsTrue();
        List<ResTag> tags = await GetAsync<List<ResTag>>(
            client,
            "/api/ResourceConfiguration/tags",
            HttpStatusCode.OK);
        await Assert.That(tags.Any(item => item.Id == tag.Id)).IsTrue();

        HttpResponseMessage groupListResponse = await client.GetAsync(
            $"/api/ResourceConfiguration/groups?categoryId={category.Id}");
        await Assert.That(groupListResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);
        List<ResGroup>? groups = await groupListResponse.Content.ReadFromJsonAsync<List<ResGroup>>();
        await Assert.That(groups).IsNotNull();
        await Assert.That(groups!.Any(item => item.Id == group.Id)).IsTrue();
        await Assert.That(groups.All(item => item.CategoryId == category.Id)).IsTrue();

        HttpResponseMessage definitionListResponse = await client.GetAsync(
            "/api/ResourceConfiguration/definitions");
        await Assert.That(definitionListResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);
        List<ResDefinitionItemDto>? definitions = await definitionListResponse.Content
            .ReadFromJsonAsync<List<ResDefinitionItemDto>>();
        await Assert.That(definitions).IsNotNull();
        ResDefinitionItemDto listed = definitions!.Single(item => item.Id == definition.Id);
        await Assert.That(listed.Properties.OrderBy(item => item.Sort).Select(item => item.Name))
            .IsEquivalentTo(["Address", "Enabled", "Label", "TestPort", "Uri", "When"]);

        environment = await PutAsync<ResEnvironment>(
            client,
            $"/api/ResourceConfiguration/environments/{environment.Id}",
            new ResEnvironmentAddDto { Name = $"Environment-Updated-{suffix}", Color = "#111111" },
            HttpStatusCode.OK);
        category = await PutAsync<ResCategory>(
            client,
            $"/api/ResourceConfiguration/categories/{category.Id}",
            new ResCategoryAddDto
            {
                Name = $"Category-Updated-{suffix}",
                CatalogCode = $"catalog-updated-{suffix}",
                Color = "#222222"
            },
            HttpStatusCode.OK);
        group = await PutAsync<ResGroup>(
            client,
            $"/api/ResourceConfiguration/groups/{group.Id}",
            new ResGroupAddDto
            {
                Name = $"Group-Updated-{suffix}",
                CategoryId = category.Id,
                Color = "#333333"
            },
            HttpStatusCode.OK);
        tag = await PutAsync<ResTag>(
            client,
            $"/api/ResourceConfiguration/tags/{tag.Id}",
            new ResTagAddDto { Name = $"Tag-Updated-{suffix}", Color = "#444444" },
            HttpStatusCode.OK);

        await Assert.That(environment.Name).IsEqualTo($"Environment-Updated-{suffix}");
        await Assert.That(category.CatalogCode).IsEqualTo($"catalog-updated-{suffix}");
        await Assert.That(group.CategoryId).IsEqualTo(category.Id);
        await Assert.That(tag.Name).IsEqualTo($"Tag-Updated-{suffix}");

        await DeleteAsync(client, $"/api/ResourceConfiguration/tags/{tag.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/groups/{group.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/environments/{environment.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/categories/{category.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/definitions/{definition.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task DefinitionApi_ShouldUpdateExistingAndAddNewProperty(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        string suffix = Guid.NewGuid().ToString("N");
        ResDefinitionItemDto definition = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            DefinitionInput(suffix),
            HttpStatusCode.OK);

        List<ResDefinitionPropertyDto> properties = definition.Properties
            .Select(property => new ResDefinitionPropertyDto
            {
                Id = property.Id,
                Name = property.Name,
                ValueType = property.ValueType,
                IsRequired = property.IsRequired,
                MaxLength = property.MaxLength,
                Sort = property.Sort
            })
            .ToList();
        properties.Add(new ResDefinitionPropertyDto
        {
            Name = $"Host-{suffix}",
            ValueType = ResValueType.String,
            IsRequired = false,
            MaxLength = 200,
            Sort = properties.Count
        });

        ResDefinitionItemDto updated = await PutAsync<ResDefinitionItemDto>(
            client,
            $"/api/ResourceConfiguration/definitions/{definition.Id}",
            new ResDefinitionUpdateDto
            {
                Name = definition.Name,
                Color = "#aa6611",
                Icon = definition.Icon,
                Properties = properties
            },
            HttpStatusCode.OK);

        await Assert.That(updated.Color).IsEqualTo("#aa6611");
        await Assert.That(updated.Properties.Any(property => property.Name == $"Host-{suffix}")).IsTrue();
        await DeleteAsync(client, $"/api/ResourceConfiguration/definitions/{definition.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceApis_ShouldValidateNormalizeFilterAndSoftDelete(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);

        ResourceCreatedDto created = await PostAsync<ResourceCreatedDto>(
            client,
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "  Filtered-resource  ",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                GroupId = fixture.Group.Id,
                DefinitionId = fixture.Definition.Id,
                TagNames = [fixture.Tag.Name, fixture.Tag.Name, "Other"],
                Values = fixture.Values
            },
            HttpStatusCode.Created);
        Guid resourceId = created.Id;

        HttpResponseMessage detailResponse = await client.GetAsync($"/api/Resource/{resourceId}");
        await Assert.That(detailResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);
        ResourceDetailDto? detail = await detailResponse.Content.ReadFromJsonAsync<ResourceDetailDto>();
        await Assert.That(detail).IsNotNull();
        await Assert.That(detail!.Name).IsEqualTo("Filtered-resource");
        await Assert.That(detail.TagNames).IsEquivalentTo([fixture.Tag.Name, "Other"]);
        await Assert.That(detail.EnvironmentName).IsEqualTo(fixture.Environment.Name);
        await Assert.That(detail.CategoryName).IsEqualTo(fixture.Category.Name);
        await Assert.That(detail.GroupName).IsEqualTo(fixture.Group.Name);
        await Assert.That(detail.Values.Select(value => value.Value))
            .IsEquivalentTo(["192.168.0.1", "2026-07-15", "true", "80", "https://example.com/", "server"]);

        JsonDocument list = await PostAsync<JsonDocument>(
            client,
            "/api/Resource/list",
            new ResourceFilterDto { EnvironmentId = fixture.Environment.Id, TagName = "Other" },
            HttpStatusCode.OK);
        await Assert.That(list.RootElement.GetProperty("count").GetInt32()).IsEqualTo(1);
        await Assert.That(list.RootElement.GetProperty("data").EnumerateArray().Single()
            .GetProperty("id").GetGuid()).IsEqualTo(resourceId);

        JsonElement row = list.RootElement.GetProperty("data").EnumerateArray().Single();
        await Assert.That(row.GetProperty("name").GetString()).IsEqualTo("Filtered-resource");
        await Assert.That(row.GetProperty("environmentIcon").GetString()).IsEqualTo("cloud");
        await Assert.That(row.GetProperty("categoryIcon").GetString()).IsEqualTo("dns");

        foreach (string searchKey in new[] { "iltered-res", fixture.Definition.Name, fixture.Tag.Name })
        {
            JsonDocument searchResult = await PostAsync<JsonDocument>(
                client,
                "/api/Resource/list",
                new ResourceFilterDto { EnvironmentId = fixture.Environment.Id, SearchKey = searchKey },
                HttpStatusCode.OK);
            await Assert.That(searchResult.RootElement.GetProperty("count").GetInt32()).IsEqualTo(1);
            await Assert.That(searchResult.RootElement.GetProperty("data").EnumerateArray().Single()
                .GetProperty("id").GetGuid()).IsEqualTo(resourceId);
        }

        JsonDocument valueSearchResult = await PostAsync<JsonDocument>(
            client,
            "/api/Resource/list",
            new ResourceFilterDto { EnvironmentId = fixture.Environment.Id, SearchKey = "server" },
            HttpStatusCode.OK);
        await Assert.That(valueSearchResult.RootElement.GetProperty("count").GetInt32()).IsEqualTo(1);
        await Assert.That(valueSearchResult.RootElement.GetProperty("data").EnumerateArray().Single()
            .GetProperty("id").GetGuid()).IsEqualTo(resourceId);

        JsonDocument noMatchResult = await PostAsync<JsonDocument>(
            client,
            "/api/Resource/list",
            new ResourceFilterDto { SearchKey = "resource-search-no-match" },
            HttpStatusCode.OK);
        await Assert.That(noMatchResult.RootElement.GetProperty("count").GetInt32()).IsEqualTo(0);

        HttpResponseMessage updateResponse = await PatchAsync(
            client,
            $"/api/Resource/{resourceId}",
            new ResourceUpdateDto
            {
                Name = "Updated-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = fixture.Definition.Id,
                TagNames = ["Updated"],
                Values = fixture.Values
            });
        if (updateResponse.StatusCode != HttpStatusCode.OK)
        {
            string error = await updateResponse.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"Resource update returned {(int)updateResponse.StatusCode}: {error}");
        }
        await Assert.That(updateResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);

        ResourceDetailDto? updated = await GetAsync<ResourceDetailDto>(
            client,
            $"/api/Resource/{resourceId}",
            HttpStatusCode.OK);
        await Assert.That(updated.GroupId).IsNull();
        await Assert.That(updated.Name).IsEqualTo("Updated-resource");
        await Assert.That(updated.TagNames).IsEquivalentTo(["Updated"]);

        await DeleteAsync(client, $"/api/Resource/{resourceId}", HttpStatusCode.OK);
        HttpResponseMessage deletedDetail = await client.GetAsync($"/api/Resource/{resourceId}");
        await Assert.That(deletedDetail.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceBatchApis_ShouldUpdateRelationsDeleteResourcesAndValidateAtomically(
        TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);
        ResEnvironment targetEnvironment = await PostAsync<ResEnvironment>(
            client,
            "/api/ResourceConfiguration/environments",
            new ResEnvironmentAddDto { Name = $"BatchEnvironment-{Guid.CreateVersion7():N}", Icon = "public", Color = "#123456" },
            HttpStatusCode.OK);
        ResCategory targetCategory = await PostAsync<ResCategory>(
            client,
            "/api/ResourceConfiguration/categories",
            new ResCategoryAddDto
            {
                Name = $"BatchCategory-{Guid.CreateVersion7():N}",
                CatalogCode = $"batch-category-{Guid.CreateVersion7():N}",
                Icon = "category",
                Color = "#654321"
            },
            HttpStatusCode.OK);
        List<Guid> resourceIds = [];

        try
        {
            foreach (string suffix in new[] { "one", "two" })
            {
                ResourceCreatedDto created = await PostAsync<ResourceCreatedDto>(
                    client,
                    "/api/Resource",
                    new ResourceAddDto
                    {
                        Name = $"Batch-{suffix}-{Guid.CreateVersion7():N}",
                        EnvironmentId = fixture.Environment.Id,
                        CategoryId = fixture.Category.Id,
                        GroupId = fixture.Group.Id,
                        DefinitionId = fixture.Definition.Id,
                        Values = fixture.Values
                    },
                    HttpStatusCode.Created);
                resourceIds.Add(created.Id);
            }

            int moved = await PatchBatchAsync(client, new ResourceBatchUpdateDto
            {
                Ids = resourceIds,
                EnvironmentId = targetEnvironment.Id
            }, HttpStatusCode.OK);
            await Assert.That(moved).IsEqualTo(2);
            await PatchBatchAsync(client, new ResourceBatchUpdateDto
            {
                Ids = resourceIds,
                CategoryId = fixture.Category.Id
            }, HttpStatusCode.OK);
            ResourceDetailDto preserved = await GetAsync<ResourceDetailDto>(
                client, $"/api/Resource/{resourceIds[0]}", HttpStatusCode.OK);
            await Assert.That(preserved.EnvironmentId).IsEqualTo(targetEnvironment.Id);
            await Assert.That(preserved.GroupId).IsEqualTo(fixture.Group.Id);
            await Assert.That(preserved.Values.Count).IsEqualTo(fixture.Values.Count);

            int updatedCount = await PatchBatchAsync(
                client,
                new ResourceBatchUpdateDto
                {
                    Ids = [resourceIds[0], resourceIds[1], resourceIds[0]],
                    EnvironmentId = targetEnvironment.Id,
                    CategoryId = targetCategory.Id
                },
                HttpStatusCode.OK);
            await Assert.That(updatedCount).IsEqualTo(2);

            foreach (Guid id in resourceIds)
            {
                ResourceDetailDto detail = await GetAsync<ResourceDetailDto>(
                    client,
                    $"/api/Resource/{id}",
                    HttpStatusCode.OK);
                await Assert.That(detail.EnvironmentId).IsEqualTo(targetEnvironment.Id);
                await Assert.That(detail.CategoryId).IsEqualTo(targetCategory.Id);
                await Assert.That(detail.GroupId).IsNull();
            }

            Guid missingId = Guid.CreateVersion7();
            using HttpResponseMessage missing = await client.PatchAsJsonAsync(
                "/api/Resource/batch",
                new ResourceBatchUpdateDto
                {
                    Ids = [resourceIds[0], missingId],
                    EnvironmentId = fixture.Environment.Id
                });
            await Assert.That(missing.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
            ResourceDetailDto unchanged = await GetAsync<ResourceDetailDto>(
                client,
                $"/api/Resource/{resourceIds[0]}",
                HttpStatusCode.OK);
            await Assert.That(unchanged.EnvironmentId).IsEqualTo(targetEnvironment.Id);

            foreach (object invalid in new object[]
            {
                new ResourceBatchUpdateDto { Ids = [], EnvironmentId = fixture.Environment.Id },
                new ResourceBatchUpdateDto { Ids = resourceIds, CategoryId = missingId },
                new ResourceBatchUpdateDto { Ids = resourceIds, EnvironmentId = missingId },
                new ResourceBatchUpdateDto { Ids = resourceIds, EnvironmentId = null, CategoryId = null },
                new ResourceBatchUpdateDto { Ids = Enumerable.Range(0, 101).Select(_ => Guid.CreateVersion7()).ToList(), EnvironmentId = fixture.Environment.Id },
            })
            {
                using HttpResponseMessage response = await client.PatchAsJsonAsync(
                    "/api/Resource/batch", invalid);
                await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
            }

            (HttpClient userClient, _) = await data.CreateSysUserClientAsync();
            using HttpResponseMessage forbidden = await userClient.PatchAsJsonAsync(
                "/api/Resource/batch",
                new ResourceBatchUpdateDto { Ids = resourceIds, EnvironmentId = fixture.Environment.Id });
            await Assert.That(forbidden.StatusCode).IsIn(HttpStatusCode.Forbidden, HttpStatusCode.Unauthorized);

            using HttpResponseMessage forbiddenDelete = await userClient.PostAsJsonAsync(
                "/api/Resource/batch-delete", new ResourceBatchDeleteDto { Ids = resourceIds });
            await Assert.That(forbiddenDelete.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);
            using HttpResponseMessage missingDelete = await client.PostAsJsonAsync(
                "/api/Resource/batch-delete", new ResourceBatchDeleteDto { Ids = [resourceIds[0], missingId] });
            await Assert.That(missingDelete.StatusCode).IsEqualTo(HttpStatusCode.NotFound);

            int deletedCount = await PostAsync<int>(
                client,
                "/api/Resource/batch-delete",
                new ResourceBatchDeleteDto { Ids = [resourceIds[0], resourceIds[1], resourceIds[0]] },
                HttpStatusCode.OK);
            await Assert.That(deletedCount).IsEqualTo(2);
            foreach (Guid id in resourceIds)
            {
                using HttpResponseMessage deleted = await client.GetAsync($"/api/Resource/{id}");
                await Assert.That(deleted.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);
            }
        }
        finally
        {
            foreach (Guid id in resourceIds)
            {
                using HttpResponseMessage cleanup = await client.DeleteAsync($"/api/Resource/{id}");
                await Assert.That(cleanup.StatusCode).IsIn(HttpStatusCode.OK, HttpStatusCode.NotFound);
            }
        }
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    [NotInParallel("resource-user-role-permissions")]
    public async Task ResourceAndFavoriteLists_ShouldPageVisibleRows(
        TestHttpClientData data)
    {
        HttpClient adminClient = data.HttpClient;
        (HttpClient ownerClient, _) = await data.CreateSysUserClientAsync();
        ResourceFixture fixture = await CreateFixtureAsync(adminClient);
        string searchKey = $"page-resource-{Guid.CreateVersion7():N}";
        List<Guid> resourceIds = [];
        Guid? userRoleId = null;

        try
        {
            foreach (string suffix in new[] { "one", "two", "three" })
            {
                ResourceCreatedDto resource = await PostAsync<ResourceCreatedDto>(
                    adminClient,
                    "/api/Resource",
                    new ResourceAddDto
                    {
                        Name = $"{searchKey}-{suffix}",
                        EnvironmentId = fixture.Environment.Id,
                        CategoryId = fixture.Category.Id,
                        GroupId = fixture.Group.Id,
                        DefinitionId = fixture.Definition.Id,
                        TagNames = [$"{searchKey}-{suffix}"],
                        Values = fixture.Values
                    },
                    HttpStatusCode.Created);
                resourceIds.Add(resource.Id);
            }

            JsonDocument firstResourcePage = await PostAsync<JsonDocument>(
                adminClient,
                "/api/Resource/list",
                new ResourceFilterDto { SearchKey = searchKey, PageIndex = 1, PageSize = 2 },
                HttpStatusCode.OK);
            await Assert.That(firstResourcePage.RootElement.GetProperty("count").GetInt32()).IsEqualTo(3);
            await Assert.That(firstResourcePage.RootElement.GetProperty("data").GetArrayLength()).IsEqualTo(2);

            JsonDocument secondResourcePage = await PostAsync<JsonDocument>(
                adminClient,
                "/api/Resource/list",
                new ResourceFilterDto { SearchKey = searchKey, PageIndex = 2, PageSize = 2 },
                HttpStatusCode.OK);
            await Assert.That(secondResourcePage.RootElement.GetProperty("count").GetInt32()).IsEqualTo(3);
            await Assert.That(secondResourcePage.RootElement.GetProperty("data").GetArrayLength()).IsEqualTo(1);
            Guid[] listedIds = firstResourcePage.RootElement.GetProperty("data").EnumerateArray()
                .Concat(secondResourcePage.RootElement.GetProperty("data").EnumerateArray())
                .Select(item => item.GetProperty("id").GetGuid())
                .ToArray();
            await Assert.That(listedIds.OrderBy(id => id)).IsEquivalentTo(resourceIds.OrderBy(id => id));

            JsonDocument roleList = await PostAsync<JsonDocument>(
                adminClient,
                "/api/SysRole/filter",
                new SysRoleFilterDto { NameValue = "User", PageSize = 100 },
                HttpStatusCode.OK);
            userRoleId = roleList.RootElement.GetProperty("data").EnumerateArray()
                .Single(item => item.GetProperty("nameValue").GetString() == "User")
                .GetProperty("id").GetGuid();
            using (HttpResponseMessage setPermissions = await adminClient.PutAsJsonAsync(
                "/api/ResourceConfiguration/permissions",
                new ResPermissionUpdateDto
                {
                    RoleId = userRoleId.Value,
                    EnvironmentIds = [fixture.Environment.Id],
                    CategoryIds = [fixture.Category.Id]
                }))
            {
                await Assert.That(setPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);
            }

            foreach (Guid resourceId in resourceIds)
            {
                await PostAsync<UserFavoriteResourceCreatedDto>(
                    ownerClient,
                    "/api/UserFavoriteResource",
                    new UserFavoriteResourceAddDto { ResourceId = resourceId },
                    HttpStatusCode.Created);
            }

            JsonDocument firstFavoritePage = await PostAsync<JsonDocument>(
                ownerClient,
                "/api/UserFavoriteResource/mine",
                new UserFavoriteResourceFilterDto { PageIndex = 1, PageSize = 2 },
                HttpStatusCode.OK);
            await Assert.That(firstFavoritePage.RootElement.GetProperty("count").GetInt32()).IsEqualTo(3);
            await Assert.That(firstFavoritePage.RootElement.GetProperty("data").GetArrayLength()).IsEqualTo(2);

            JsonDocument secondFavoritePage = await PostAsync<JsonDocument>(
                ownerClient,
                "/api/UserFavoriteResource/mine",
                new UserFavoriteResourceFilterDto { PageIndex = 2, PageSize = 2 },
                HttpStatusCode.OK);
            await Assert.That(secondFavoritePage.RootElement.GetProperty("count").GetInt32()).IsEqualTo(3);
            await Assert.That(secondFavoritePage.RootElement.GetProperty("data").GetArrayLength()).IsEqualTo(1);
            Guid[] favoriteIds = firstFavoritePage.RootElement.GetProperty("data").EnumerateArray()
                .Concat(secondFavoritePage.RootElement.GetProperty("data").EnumerateArray())
                .Select(item => item.GetProperty("resourceId").GetGuid())
                .ToArray();
            await Assert.That(favoriteIds.OrderBy(id => id)).IsEquivalentTo(resourceIds.OrderBy(id => id));
        }
        finally
        {
            foreach (Guid resourceId in resourceIds)
            {
                await DeleteAsync(ownerClient, $"/api/UserFavoriteResource/{resourceId}", HttpStatusCode.OK);
                await DeleteAsync(adminClient, $"/api/Resource/{resourceId}", HttpStatusCode.OK);
            }

            if (userRoleId.HasValue)
            {
                using HttpResponseMessage clearPermissions = await adminClient.PutAsJsonAsync(
                    "/api/ResourceConfiguration/permissions",
                    new ResPermissionUpdateDto
                    {
                        RoleId = userRoleId.Value,
                        EnvironmentIds = [],
                        CategoryIds = []
                    });
                await Assert.That(clearPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);
            }
        }
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task UserResourceApis_ShouldEnforceSysUserVisibilityAndApprovePublicRequests(
        TestHttpClientData data)
    {
        HttpClient adminClient = data.HttpClient;
        (HttpClient ownerClient, Guid ownerId) = await data.CreateSysUserClientAsync();
        (HttpClient otherClient, _) = await data.CreateSysUserClientAsync();
        ResourceFixture fixture = await CreateFixtureAsync(adminClient);
        UserResourceAddDto input = new()
        {
            Name = "Private-user-resource",
            DefinitionId = fixture.Definition.Id,
            Status = UserResourceStatus.Private,
            Values = fixture.Values
        };

        UserResourceCreatedDto privateCreated = await PostAsync<UserResourceCreatedDto>(
            ownerClient,
            "/api/UserResource",
            input,
            HttpStatusCode.Created);
        UserResourceDetailDto privateDetail = await GetAsync<UserResourceDetailDto>(
            ownerClient,
            $"/api/UserResource/{privateCreated.Id}",
            HttpStatusCode.OK);
        await Assert.That(privateDetail.UserId).IsEqualTo(ownerId);
        await Assert.That(privateDetail.Status).IsEqualTo(UserResourceStatus.Private);
        await Assert.That(privateDetail.Name).IsEqualTo("Private-user-resource");
        await Assert.That(privateDetail.AuditStatus).IsEqualTo(UserResourceAuditStatus.NotRequired);
        await Assert.That(privateDetail.Values.Select(value => value.Value))
            .IsEquivalentTo(["192.168.0.1", "2026-07-15", "true", "80", "https://example.com/", "server"]);

        JsonDocument ownerMine = await PostAsync<JsonDocument>(
            ownerClient,
            "/api/UserResource/mine",
            new UserResourceFilterDto(),
            HttpStatusCode.OK);
        await Assert.That(ownerMine.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("id").GetGuid() == privateCreated.Id)).IsTrue();

        using HttpResponseMessage otherPrivateDetail = await otherClient.GetAsync(
            $"/api/UserResource/{privateCreated.Id}");
        await Assert.That(otherPrivateDetail.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);
        using HttpResponseMessage adminPrivateDetail = await adminClient.GetAsync(
            $"/api/UserResource/{privateCreated.Id}");
        await Assert.That(adminPrivateDetail.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

        using HttpResponseMessage ownerReview = await ownerClient.PostAsJsonAsync(
            "/api/UserResource/review",
            new UserResourceFilterDto());
        await Assert.That(ownerReview.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

        HttpResponseMessage privateUpdate = await ownerClient.PatchAsJsonAsync(
            $"/api/UserResource/{privateCreated.Id}",
            new UserResourceUpdateDto
            {
                Name = "Private-user-resource-updated",
                DefinitionId = fixture.Definition.Id,
                Status = UserResourceStatus.Private,
                Values = fixture.Values
            });
        await Assert.That(privateUpdate.StatusCode).IsEqualTo(HttpStatusCode.OK);
        UserResourceDetailDto privateUpdated = await GetAsync<UserResourceDetailDto>(
            ownerClient,
            $"/api/UserResource/{privateCreated.Id}",
            HttpStatusCode.OK);
        await Assert.That(privateUpdated.Name).IsEqualTo("Private-user-resource-updated");

        UserResourceCreatedDto publicCreated = await PostAsync<UserResourceCreatedDto>(
            ownerClient,
            "/api/UserResource",
            new UserResourceAddDto
            {
                Name = "Public-user-resource",
                DefinitionId = fixture.Definition.Id,
                Status = UserResourceStatus.ApplyPublic,
                Values = fixture.Values
            },
            HttpStatusCode.Created);

        JsonDocument reviewList = await PostAsync<JsonDocument>(
            adminClient,
            "/api/UserResource/review",
            new UserResourceFilterDto(),
            HttpStatusCode.OK);
        await Assert.That(reviewList.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("id").GetGuid() == publicCreated.Id)).IsTrue();
        await Assert.That(reviewList.RootElement.GetProperty("data").EnumerateArray()
            .Single(item => item.GetProperty("id").GetGuid() == publicCreated.Id)
            .GetProperty("name").GetString()).IsEqualTo("Public-user-resource");
        await Assert.That(reviewList.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("id").GetGuid() == privateCreated.Id)).IsFalse();

        using HttpResponseMessage ownerApprove = await ownerClient.PostAsJsonAsync(
            $"/api/UserResource/{publicCreated.Id}/approve",
            new UserResourceReviewDto
            {
                Name = "Owner-approved-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                GroupId = fixture.Group.Id,
                TagNames = [fixture.Tag.Name]
            });
        await Assert.That(ownerApprove.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

        HttpResponseMessage approve = await adminClient.PostAsJsonAsync(
            $"/api/UserResource/{publicCreated.Id}/approve",
            new UserResourceReviewDto
            {
                Name = "Approved-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                GroupId = fixture.Group.Id,
                TagNames = [fixture.Tag.Name],
                ReviewComment = "Approved"
            });
        await Assert.That(approve.StatusCode).IsEqualTo(HttpStatusCode.OK);

        UserResourceDetailDto approved = await GetAsync<UserResourceDetailDto>(
            ownerClient,
            $"/api/UserResource/{publicCreated.Id}",
            HttpStatusCode.OK);
        await Assert.That(approved.UserId).IsEqualTo(ownerId);
        await Assert.That(approved.AuditStatus).IsEqualTo(UserResourceAuditStatus.Approved);
        await Assert.That(approved.ApprovedResourceId).IsNotNull();
        ResourceDetailDto createdResource = await GetAsync<ResourceDetailDto>(
            adminClient,
            $"/api/Resource/{approved.ApprovedResourceId}",
            HttpStatusCode.OK);
        await Assert.That(createdResource.Name).IsEqualTo("Approved-resource");
        await Assert.That(createdResource.EnvironmentId).IsEqualTo(fixture.Environment.Id);
        await Assert.That(createdResource.CategoryId).IsEqualTo(fixture.Category.Id);
        await Assert.That(createdResource.GroupId).IsEqualTo(fixture.Group.Id);

        JsonDocument reviewAfterApproval = await PostAsync<JsonDocument>(
            adminClient,
            "/api/UserResource/review",
            new UserResourceFilterDto(),
            HttpStatusCode.OK);
        await Assert.That(reviewAfterApproval.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("id").GetGuid() == publicCreated.Id)).IsFalse();

        await DeleteAsync(ownerClient, $"/api/UserResource/{privateCreated.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    [NotInParallel("resource-user-role-permissions")]
    public async Task UserFavoriteResourceApis_ShouldRestrictToVisibleResourcesAndSupportCancellation(
        TestHttpClientData data)
    {
        HttpClient adminClient = data.HttpClient;
        (HttpClient ownerClient, _) = await data.CreateSysUserClientAsync();
        (HttpClient otherClient, _) = await data.CreateSysUserClientAsync();
        ResourceFixture fixture = await CreateFixtureAsync(adminClient);

        ResourceCreatedDto resource = await PostAsync<ResourceCreatedDto>(
            adminClient,
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "Favorite-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                GroupId = fixture.Group.Id,
                DefinitionId = fixture.Definition.Id,
                TagNames = [fixture.Tag.Name],
                Values = fixture.Values
            },
            HttpStatusCode.Created);

        using HttpResponseMessage denied = await ownerClient.PostAsJsonAsync(
            "/api/UserFavoriteResource",
            new UserFavoriteResourceAddDto { ResourceId = resource.Id });
        await Assert.That(denied.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

        JsonDocument roleList = await PostAsync<JsonDocument>(
            adminClient,
            "/api/SysRole/filter",
            new SysRoleFilterDto { NameValue = "User", PageSize = 100 },
            HttpStatusCode.OK);
        Guid userRoleId = roleList.RootElement.GetProperty("data").EnumerateArray()
            .Single(item => item.GetProperty("nameValue").GetString() == "User")
            .GetProperty("id")
            .GetGuid();

        HttpResponseMessage setPermissions = await adminClient.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = userRoleId,
                EnvironmentIds = [fixture.Environment.Id],
                CategoryIds = [fixture.Category.Id]
            });
        await Assert.That(setPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);

        UserFavoriteResourceCreatedDto favorite = await PostAsync<UserFavoriteResourceCreatedDto>(
            ownerClient,
            "/api/UserFavoriteResource",
            new UserFavoriteResourceAddDto { ResourceId = resource.Id },
            HttpStatusCode.Created);
        await Assert.That(favorite.ResourceId).IsEqualTo(resource.Id);

        using HttpResponseMessage duplicate = await ownerClient.PostAsJsonAsync(
            "/api/UserFavoriteResource",
            new UserFavoriteResourceAddDto { ResourceId = resource.Id });
        await Assert.That(duplicate.StatusCode).IsEqualTo(HttpStatusCode.Conflict);

        async Task<JsonElement> BrowseCardsAsync(HttpClient client, bool favoritesOnly)
        {
            var page = await PostAsync<JsonDocument>(
                client,
                "/api/Resource/browse",
                new ResourceBrowseFilterDto
                {
                    DefinitionId = fixture.Definition.Id,
                    FavoritesOnly = favoritesOnly
                },
                HttpStatusCode.OK);
            return page.RootElement.GetProperty("data");
        }

        var pinned = (await BrowseCardsAsync(ownerClient, true)).EnumerateArray().Single();
        await Assert.That(pinned.GetProperty("id").GetGuid()).IsEqualTo(resource.Id);
        await Assert.That(pinned.GetProperty("isFavorite").GetBoolean()).IsTrue();
        await Assert.That(pinned.TryGetProperty("values", out _)).IsFalse();
        var visibleCard = (await BrowseCardsAsync(ownerClient, false)).EnumerateArray().Single();
        await Assert.That(visibleCard.GetProperty("isFavorite").GetBoolean()).IsTrue();
        await Assert.That((await BrowseCardsAsync(otherClient, true)).GetArrayLength()).IsEqualTo(0);

        JsonDocument ownerMine = await PostAsync<JsonDocument>(
            ownerClient,
            "/api/UserFavoriteResource/mine",
            new UserFavoriteResourceFilterDto { PageSize = 20 },
            HttpStatusCode.OK);
        JsonElement ownerItem = ownerMine.RootElement.GetProperty("data")
            .EnumerateArray()
            .Single(item => item.GetProperty("resourceId").GetGuid() == resource.Id);
        await Assert.That(ownerItem.GetProperty("id").GetGuid()).IsEqualTo(favorite.Id);
        await Assert.That(ownerItem.GetProperty("resource").GetProperty("id").GetGuid())
            .IsEqualTo(resource.Id);

        UserFavoriteResourceDetailDto detail = await GetAsync<UserFavoriteResourceDetailDto>(
            ownerClient,
            $"/api/UserFavoriteResource/{resource.Id}",
            HttpStatusCode.OK);
        await Assert.That(detail.Id).IsEqualTo(favorite.Id);
        await Assert.That(detail.Resource.Id).IsEqualTo(resource.Id);
        await Assert.That(detail.Resource.Values.Select(value => value.Value))
            .IsEquivalentTo(["192.168.0.1", "2026-07-15", "true", "80", "https://example.com/", "server"]);

        JsonDocument otherMineBefore = await PostAsync<JsonDocument>(
            otherClient,
            "/api/UserFavoriteResource/mine",
            new UserFavoriteResourceFilterDto { PageSize = 20 },
            HttpStatusCode.OK);
        await Assert.That(otherMineBefore.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("resourceId").GetGuid() == resource.Id)).IsFalse();
        using HttpResponseMessage otherDetail = await otherClient.GetAsync(
            $"/api/UserFavoriteResource/{resource.Id}");
        await Assert.That(otherDetail.StatusCode).IsEqualTo(HttpStatusCode.NotFound);

        UserFavoriteResourceCreatedDto otherFavorite = await PostAsync<UserFavoriteResourceCreatedDto>(
            otherClient,
            "/api/UserFavoriteResource",
            new UserFavoriteResourceAddDto { ResourceId = resource.Id },
            HttpStatusCode.Created);
        await Assert.That(otherFavorite.ResourceId).IsEqualTo(resource.Id);

        await DeleteAsync(ownerClient, $"/api/UserFavoriteResource/{resource.Id}", HttpStatusCode.OK);
        await Assert.That((await BrowseCardsAsync(ownerClient, true)).GetArrayLength()).IsEqualTo(0);
        var unpinned = (await BrowseCardsAsync(ownerClient, false)).EnumerateArray().Single();
        await Assert.That(unpinned.GetProperty("isFavorite").GetBoolean()).IsFalse();
        JsonDocument ownerMineAfterRemove = await PostAsync<JsonDocument>(
            ownerClient,
            "/api/UserFavoriteResource/mine",
            new UserFavoriteResourceFilterDto { PageSize = 20 },
            HttpStatusCode.OK);
        await Assert.That(ownerMineAfterRemove.RootElement.GetProperty("data").EnumerateArray()
            .Any(item => item.GetProperty("resourceId").GetGuid() == resource.Id)).IsFalse();

        using HttpResponseMessage removedDetail = await ownerClient.GetAsync(
            $"/api/UserFavoriteResource/{resource.Id}");
        await Assert.That(removedDetail.StatusCode).IsEqualTo(HttpStatusCode.NotFound);

        UserFavoriteResourceCreatedDto favoriteAgain = await PostAsync<UserFavoriteResourceCreatedDto>(
            ownerClient,
            "/api/UserFavoriteResource",
            new UserFavoriteResourceAddDto { ResourceId = resource.Id },
            HttpStatusCode.Created);
        await Assert.That(favoriteAgain.ResourceId).IsEqualTo(resource.Id);

        await DeleteAsync(ownerClient, $"/api/UserFavoriteResource/{resource.Id}", HttpStatusCode.OK);
        await DeleteAsync(otherClient, $"/api/UserFavoriteResource/{resource.Id}", HttpStatusCode.OK);

        HttpResponseMessage clearPermissions = await adminClient.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = userRoleId,
                EnvironmentIds = [],
                CategoryIds = []
            });
        await Assert.That(clearPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await DeleteAsync(adminClient, $"/api/Resource/{resource.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    [NotInParallel("resource-user-role-permissions")]
    public async Task ResourceBrowse_ShouldApplyPermissionsAndReturnPrivacySafeCards(
        TestHttpClientData data)
    {
        HttpClient adminClient = data.HttpClient;
        (HttpClient userClient, _) = await data.CreateSysUserClientAsync();
        ResourceFixture fixture = await CreateFixtureAsync(adminClient, includeDescription: true);
        ResourceCreatedDto created = await PostAsync<ResourceCreatedDto>(
            adminClient,
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "Browse-visible-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = fixture.Definition.Id,
                Values = fixture.Values
            },
            HttpStatusCode.Created);
        Guid? userRoleId = null;

        try
        {
            using HttpClient unauthorizedClient = (GlobalHooks.App ?? throw new InvalidOperationException(
                "AppHost is not running.")).CreateHttpClient("ApiService");
            using HttpResponseMessage unauthorized = await unauthorizedClient.PostAsJsonAsync(
                "/api/Resource/browse",
                new ResourceBrowseFilterDto());
            await Assert.That(unauthorized.StatusCode).IsIn(HttpStatusCode.Unauthorized, HttpStatusCode.Forbidden);

            ResourceBrowseOptionsDto beforeOptions = await GetAsync<ResourceBrowseOptionsDto>(
                userClient,
                "/api/Resource/browse-options",
                HttpStatusCode.OK);
            await Assert.That(beforeOptions.Environments.Any(item => item.Id == fixture.Environment.Id)).IsFalse();
            JsonDocument beforePage = await PostAsync<JsonDocument>(
                userClient,
                "/api/Resource/browse",
                new ResourceBrowseFilterDto { EnvironmentId = fixture.Environment.Id, SearchKey = "Browse-visible" },
                HttpStatusCode.OK);
            await Assert.That(beforePage.RootElement.GetProperty("count").GetInt32()).IsEqualTo(0);
            using HttpResponseMessage deniedDetail = await userClient.GetAsync($"/api/Resource/{created.Id}");
            await Assert.That(deniedDetail.StatusCode).IsEqualTo(HttpStatusCode.Forbidden);

            JsonDocument roleList = await PostAsync<JsonDocument>(
                adminClient,
                "/api/SysRole/filter",
                new SysRoleFilterDto { NameValue = "User", PageSize = 100 },
                HttpStatusCode.OK);
            userRoleId = roleList.RootElement.GetProperty("data").EnumerateArray()
                .Single(item => item.GetProperty("nameValue").GetString() == "User")
                .GetProperty("id")
                .GetGuid();

            using HttpResponseMessage setPermissions = await adminClient.PutAsJsonAsync(
                "/api/ResourceConfiguration/permissions",
                new ResPermissionUpdateDto
                {
                    RoleId = userRoleId.Value,
                    EnvironmentIds = [fixture.Environment.Id],
                    CategoryIds = [fixture.Category.Id]
                });
            await Assert.That(setPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);

            ResourceBrowseOptionsDto options = await GetAsync<ResourceBrowseOptionsDto>(
                userClient,
                "/api/Resource/browse-options",
                HttpStatusCode.OK);
            await Assert.That(options.Environments.Any(item => item.Id == fixture.Environment.Id)).IsTrue();
            await Assert.That(options.Definitions.Single(item => item.Id == fixture.Definition.Id).Color).IsEqualTo("#247abc");
            await Assert.That(options.Categories.Any(item => item.Id == fixture.Category.Id)).IsTrue();

            JsonDocument page = await PostAsync<JsonDocument>(
                userClient,
                "/api/Resource/browse",
                new ResourceBrowseFilterDto
                {
                    EnvironmentId = fixture.Environment.Id,
                    DefinitionId = fixture.Definition.Id,
                    CategoryId = fixture.Category.Id,
                    SearchKey = "Browse-visible"
                },
                HttpStatusCode.OK);
            JsonElement row = page.RootElement.GetProperty("data").EnumerateArray().Single();
            ResourceBrowseItemDto card = row.Deserialize<ResourceBrowseItemDto>(JsonSerializerOptions.Web)!;
            await Assert.That(card.Id).IsEqualTo(created.Id);
            await Assert.That(card.Name).IsEqualTo("Browse-visible-resource");
            await Assert.That(card.EnvironmentName).IsEqualTo(fixture.Environment.Name);
            await Assert.That(card.CategoryName).IsEqualTo(fixture.Category.Name);
            await Assert.That(card.DefinitionColor).IsEqualTo("#247abc");
            await Assert.That(card.DefinitionName).IsEqualTo(fixture.Definition.Name);
            await Assert.That(card.Description).IsEqualTo("团队文档入口");

            await Assert.That(row.TryGetProperty("values", out _)).IsFalse();
            string serialized = row.GetRawText();
            await Assert.That(serialized.Contains("192.168", StringComparison.Ordinal)).IsFalse();
            await Assert.That(serialized.Contains("server", StringComparison.Ordinal)).IsFalse();

            foreach ((string keyword, int expected) in new[] { ("文", 1), (fixture.Definition.Name, 1), ("192.168", 0), ("server", 0) })
            {
                using JsonDocument result = await PostAsync<JsonDocument>(
                    userClient,
                    "/api/Resource/browse",
                    new ResourceBrowseFilterDto
                    {
                        EnvironmentId = fixture.Environment.Id,
                        SearchKey = keyword
                    },
                    HttpStatusCode.OK);
                await Assert.That(result.RootElement.GetProperty("count").GetInt32()).IsEqualTo(expected);
            }

            using HttpResponseMessage detail = await userClient.GetAsync($"/api/Resource/{created.Id}");
            await Assert.That(detail.StatusCode).IsEqualTo(HttpStatusCode.OK);
        }
        finally
        {
            await DeleteAsync(adminClient, $"/api/Resource/{created.Id}", HttpStatusCode.OK);
            if (userRoleId.HasValue)
            {
                using HttpResponseMessage clearPermissions = await adminClient.PutAsJsonAsync(
                    "/api/ResourceConfiguration/permissions",
                    new ResPermissionUpdateDto
                    {
                        RoleId = userRoleId.Value,
                        EnvironmentIds = [],
                        CategoryIds = []
                    });
                await Assert.That(clearPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);
            }
        }
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    public async Task ResourceAndDefinitionApis_ShouldRejectInvalidValuesAndReferencedDeletes(
        TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);

        HttpResponseMessage missingRequired = await client.PostAsJsonAsync(
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "Missing-values-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = fixture.Definition.Id,
                Values = []
            });
        await Assert.That(missingRequired.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);

        HttpResponseMessage missingName = await client.PostAsJsonAsync(
            "/api/Resource",
            new
            {
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                DefinitionId = fixture.Definition.Id,
                Values = fixture.Values
            });
        await Assert.That(missingName.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        foreach (string invalidName in new[] { "    ", new string('a', 201) })
        {
            using HttpResponseMessage invalid = await client.PostAsJsonAsync(
                "/api/Resource",
                new ResourceAddDto
                {
                    Name = invalidName,
                    EnvironmentId = fixture.Environment.Id,
                    CategoryId = fixture.Category.Id,
                    DefinitionId = fixture.Definition.Id,
                    Values = fixture.Values
                });
            await Assert.That(invalid.StatusCode).IsEqualTo(HttpStatusCode.BadRequest);
        }

        ResourceCreatedDto created = await PostAsync<ResourceCreatedDto>(
            client,
            "/api/Resource",
            new ResourceAddDto
            {
                Name = "Referenced-resource",
                EnvironmentId = fixture.Environment.Id,
                CategoryId = fixture.Category.Id,
                GroupId = fixture.Group.Id,
                DefinitionId = fixture.Definition.Id,
                Values = fixture.Values
            },
            HttpStatusCode.Created);

        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/environments/{fixture.Environment.Id}",
            HttpStatusCode.Conflict);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/categories/{fixture.Category.Id}",
            HttpStatusCode.Conflict);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/definitions/{fixture.Definition.Id}",
            HttpStatusCode.Conflict);
        await DeleteAsync(
            client,
            $"/api/ResourceConfiguration/groups/{fixture.Group.Id}",
            HttpStatusCode.Conflict);

        HttpResponseMessage removeReferencedProperty = await client.PutAsJsonAsync(
            $"/api/ResourceConfiguration/definitions/{fixture.Definition.Id}",
            new ResDefinitionAddDto
            {
                Name = fixture.Definition.Name,
                Properties = fixture.Definition.Properties
                    .Where(property => property.Id != fixture.AddressProperty.Id)
                    .Select(property => new ResDefinitionPropertyDto
                    {
                        Id = property.Id,
                        Name = property.Name,
                        ValueType = property.ValueType,
                        IsRequired = property.IsRequired,
                        MaxLength = property.MaxLength,
                        Sort = property.Sort
                    })
                    .ToList()
            });
        await Assert.That(removeReferencedProperty.StatusCode).IsEqualTo(HttpStatusCode.Conflict);

        HttpResponseMessage updateSharedProperty = await client.PutAsJsonAsync(
            $"/api/ResourceConfiguration/definitions/{fixture.Definition.Id}",
            new ResDefinitionAddDto
            {
                Name = fixture.Definition.Name,
                Properties = fixture.Definition.Properties
                    .Select(property => new ResDefinitionPropertyDto
                    {
                        Id = property.Id,
                        Name = property.Name == "Address" ? $"Host-{Guid.NewGuid():N}" : property.Name,
                        ValueType = property.ValueType,
                        IsRequired = property.IsRequired,
                        MaxLength = property.MaxLength,
                        Sort = property.Sort
                    })
                    .ToList()
            });
        await Assert.That(updateSharedProperty.StatusCode).IsEqualTo(HttpStatusCode.Conflict);

        await DeleteAsync(client, $"/api/Resource/{created.Id}", HttpStatusCode.OK);
    }

    [ClassDataSource<TestHttpClientData>(Shared = SharedType.None)]
    [Test]
    [NotInParallel("resource-user-role-permissions")]
    public async Task PermissionApi_ShouldReplaceRoleEnvironmentAndCategorySelections(TestHttpClientData data)
    {
        HttpClient client = data.HttpClient;
        ResourceFixture fixture = await CreateFixtureAsync(client);
        JsonDocument roleList = await PostAsync<JsonDocument>(
            client,
            "/api/SysRole/filter",
            new SysRoleFilterDto { PageSize = 20 },
            HttpStatusCode.OK);
        Guid[] roleIds = roleList.RootElement.GetProperty("data").EnumerateArray()
            .Select(item => item.GetProperty("id").GetGuid())
            .Distinct()
            .Take(2)
            .ToArray();
        await Assert.That(roleIds.Length).IsEqualTo(2);
        Guid roleId = roleIds[0];
        Guid otherRoleId = roleIds[1];

        ResEnvironment secondEnvironment = await PostAsync<ResEnvironment>(
            client,
            "/api/ResourceConfiguration/environments",
            new ResEnvironmentAddDto
            {
                Name = $"PermissionEnvironment-{Guid.CreateVersion7():N}",
                Icon = "cloud",
                Color = "#123456"
            },
            HttpStatusCode.OK);
        ResCategory secondCategory = await PostAsync<ResCategory>(
            client,
            "/api/ResourceConfiguration/categories",
            new ResCategoryAddDto
            {
                Name = $"PermissionCategory-{Guid.CreateVersion7():N}",
                CatalogCode = $"permission-category-{Guid.CreateVersion7():N}",
                Icon = "category",
                Color = "#654321"
            },
            HttpStatusCode.OK);

        HttpResponseMessage setResponse = await client.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = roleId,
                EnvironmentIds = [fixture.Environment.Id, secondEnvironment.Id, fixture.Environment.Id],
                CategoryIds = [fixture.Category.Id, secondCategory.Id]
            });
        await Assert.That(setResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);

        ResPermissionItemDto permissions = await GetAsync<ResPermissionItemDto>(
            client,
            $"/api/ResourceConfiguration/permissions?roleId={roleId}",
            HttpStatusCode.OK);
        await Assert.That(permissions.RoleId).IsEqualTo(roleId);
        await Assert.That(permissions.EnvironmentIds).IsEquivalentTo([fixture.Environment.Id, secondEnvironment.Id]);
        await Assert.That(permissions.CategoryIds).IsEquivalentTo([fixture.Category.Id, secondCategory.Id]);
        await Assert.That(permissions.HasPartialAccess).IsFalse();

        HttpResponseMessage setOtherResponse = await client.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = otherRoleId,
                EnvironmentIds = [fixture.Environment.Id],
                CategoryIds = [fixture.Category.Id]
            });
        await Assert.That(setOtherResponse.StatusCode).IsEqualTo(HttpStatusCode.OK);

        ResPermissionItemDto otherPermissions = await GetAsync<ResPermissionItemDto>(
            client,
            $"/api/ResourceConfiguration/permissions?roleId={otherRoleId}",
            HttpStatusCode.OK);
        await Assert.That(otherPermissions.EnvironmentIds).IsEquivalentTo([fixture.Environment.Id]);
        await Assert.That(otherPermissions.CategoryIds).IsEquivalentTo([fixture.Category.Id]);

        HttpResponseMessage clearPermissions = await client.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = roleId,
                EnvironmentIds = [],
                CategoryIds = []
            });
        await Assert.That(clearPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);

        ResPermissionItemDto clearedPermissions = await GetAsync<ResPermissionItemDto>(
            client,
            $"/api/ResourceConfiguration/permissions?roleId={roleId}",
            HttpStatusCode.OK);
        await Assert.That(clearedPermissions.EnvironmentIds).IsEmpty();
        await Assert.That(clearedPermissions.CategoryIds).IsEmpty();

        ResPermissionItemDto preservedOtherPermissions = await GetAsync<ResPermissionItemDto>(
            client,
            $"/api/ResourceConfiguration/permissions?roleId={otherRoleId}",
            HttpStatusCode.OK);
        await Assert.That(preservedOtherPermissions.EnvironmentIds).IsEquivalentTo([fixture.Environment.Id]);
        await Assert.That(preservedOtherPermissions.CategoryIds).IsEquivalentTo([fixture.Category.Id]);

        HttpResponseMessage clearOtherPermissions = await client.PutAsJsonAsync(
            "/api/ResourceConfiguration/permissions",
            new ResPermissionUpdateDto
            {
                RoleId = otherRoleId,
                EnvironmentIds = [],
                CategoryIds = []
            });
        await Assert.That(clearOtherPermissions.StatusCode).IsEqualTo(HttpStatusCode.OK);

        await DeleteAsync(client, $"/api/ResourceConfiguration/categories/{secondCategory.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/environments/{secondEnvironment.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/groups/{fixture.Group.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/categories/{fixture.Category.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/environments/{fixture.Environment.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/definitions/{fixture.Definition.Id}", HttpStatusCode.OK);
        await DeleteAsync(client, $"/api/ResourceConfiguration/tags/{fixture.Tag.Id}", HttpStatusCode.OK);
    }

    private static ResDefinitionAddDto DefinitionInput(string suffix)
    {
        return new ResDefinitionAddDto
        {
            Name = $"Definition-{suffix}",
            Color = "#247abc",
            Properties =
            [
                new() { Name = "Address", ValueType = ResValueType.IPAddress, IsRequired = true, MaxLength = 40, Sort = 2 },
                new() { Name = "Enabled", ValueType = ResValueType.Boolean, IsRequired = true, MaxLength = 10, Sort = 3 },
                new() { Name = "Label", ValueType = ResValueType.String, IsRequired = true, MaxLength = 60, Sort = 6 },
                new() { Name = "TestPort", ValueType = ResValueType.Number, IsRequired = true, MaxLength = 10, Sort = 1 },
                new() { Name = "Uri", ValueType = ResValueType.Uri, IsRequired = true, MaxLength = 200, Sort = 5 },
                new() { Name = "When", ValueType = ResValueType.Date, IsRequired = true, MaxLength = 20, Sort = 4 }
            ]
        };
    }

    private static async Task<ResourceFixture> CreateFixtureAsync(HttpClient client, bool includeDescription = false)
    {
        string suffix = Guid.NewGuid().ToString("N");
        ResEnvironment environment = await PostAsync<ResEnvironment>(
            client,
            "/api/ResourceConfiguration/environments",
            new ResEnvironmentAddDto { Name = $"Environment-{suffix}", Icon = "cloud", Color = "#123456" },
            HttpStatusCode.OK);
        ResCategory category = await PostAsync<ResCategory>(
            client,
            "/api/ResourceConfiguration/categories",
            new ResCategoryAddDto
            {
                Name = $"Category-{suffix}",
                Icon = "dns",
                CatalogCode = $"catalog-{suffix}",
                Color = "#654321"
            },
            HttpStatusCode.OK);
        ResGroup group = await PostAsync<ResGroup>(
            client,
            "/api/ResourceConfiguration/groups",
            new ResGroupAddDto { Name = $"Group-{suffix}", CategoryId = category.Id, Color = "#abcdef" },
            HttpStatusCode.OK);
        ResTag tag = await PostAsync<ResTag>(
            client,
            "/api/ResourceConfiguration/tags",
            new ResTagAddDto { Name = $"Tag-{suffix}", Color = "#fedcba" },
            HttpStatusCode.OK);
        var input = DefinitionInput(suffix);
        if (includeDescription)
        {
            input.Properties.Add(new ResDefinitionPropertyDto
            {
                Name = "描述",
                ValueType = ResValueType.String,
                Sort = 7
            });
        }

        ResDefinitionItemDto definition = await PostAsync<ResDefinitionItemDto>(
            client,
            "/api/ResourceConfiguration/definitions",
            input,
            HttpStatusCode.OK);

        ResDefinitionPropertyItemDto address = definition.Properties.Single(property => property.Name == "Address");
        ResDefinitionPropertyItemDto enabled = definition.Properties.Single(property => property.Name == "Enabled");
        ResDefinitionPropertyItemDto label = definition.Properties.Single(property => property.Name == "Label");
        ResDefinitionPropertyItemDto port = definition.Properties.Single(property => property.Name == "TestPort");
        ResDefinitionPropertyItemDto uri = definition.Properties.Single(property => property.Name == "Uri");
        ResDefinitionPropertyItemDto when = definition.Properties.Single(property => property.Name == "When");

        var fixture = new ResourceFixture(
            environment,
            category,
            group,
            tag,
            definition,
            address,
            [
                new ResourceValueDto { DefinitionPropertyId = address.Id, Value = "192.168.000.001" },
                new ResourceValueDto { DefinitionPropertyId = enabled.Id, Value = "TRUE" },
                new ResourceValueDto { DefinitionPropertyId = label.Id, Value = "server" },
                new ResourceValueDto { DefinitionPropertyId = port.Id, Value = "80" },
                new ResourceValueDto { DefinitionPropertyId = uri.Id, Value = "https://example.com" },
                new ResourceValueDto { DefinitionPropertyId = when.Id, Value = "2026-07-15" }
            ]);
        if (includeDescription)
        {
            fixture.Values.Add(new ResourceValueDto
            {
                DefinitionPropertyId = definition.Properties.Single(property => property.Name == "描述").Id,
                Value = "团队文档入口"
            });
        }

        return fixture;
    }

    private static async Task<T> GetAsync<T>(HttpClient client, string path, HttpStatusCode status)
    {
        HttpResponseMessage response = await client.GetAsync(path);
        await Assert.That(response.StatusCode).IsEqualTo(status);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException($"Response for {path} was empty.");
    }

    private static async Task<T> PostAsync<T>(
        HttpClient client,
        string path,
        object body,
        HttpStatusCode status)
    {
        HttpResponseMessage response = await client.PostAsJsonAsync(path, body);
        await Assert.That(response.StatusCode).IsEqualTo(status);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException($"Response for {path} was empty.");
    }

    private static async Task<T> PutAsync<T>(
        HttpClient client,
        string path,
        object body,
        HttpStatusCode status)
    {
        HttpResponseMessage response = await client.PutAsJsonAsync(path, body);
        if (response.StatusCode != status)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"PUT {path} returned {(int)response.StatusCode}: {error}");
        }
        await Assert.That(response.StatusCode).IsEqualTo(status);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException($"Response for {path} was empty.");
    }

    private static async Task<HttpResponseMessage> PatchAsync(HttpClient client, string path, object body)
    {
        return await client.PatchAsJsonAsync(path, body);
    }

    private static async Task<int> PatchBatchAsync(
        HttpClient client,
        ResourceBatchUpdateDto input,
        HttpStatusCode status)
    {
        using HttpResponseMessage response = await client.PatchAsJsonAsync("/api/Resource/batch", input);
        if (response.StatusCode != status)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"PATCH /api/Resource/batch returned {(int)response.StatusCode}: {error}");
        }

        return await response.Content.ReadFromJsonAsync<int>();
    }

    private static async Task DeleteAsync(HttpClient client, string path, HttpStatusCode status)
    {
        HttpResponseMessage response = await client.DeleteAsync(path);
        if (response.StatusCode != status)
        {
            string error = await response.Content.ReadAsStringAsync();
            throw new InvalidOperationException(
                $"DELETE {path} returned {(int)response.StatusCode}: {error}");
        }
        await Assert.That(response.StatusCode).IsEqualTo(status);
    }

    private sealed record ResourceFixture(
        ResEnvironment Environment,
        ResCategory Category,
        ResGroup Group,
        ResTag Tag,
        ResDefinitionItemDto Definition,
        ResDefinitionPropertyItemDto AddressProperty,
        List<ResourceValueDto> Values);
}
