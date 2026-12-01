using System.Net;
using System.Text.Json.Nodes;
using ApiService.OpenApi;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;

namespace UnitTest;

public sealed class OperationIdTransformerTests
{
    [Test]
    public async Task ExplicitOperationId_IsPreserved()
    {
        await using WebApplication app = BuildApplication();
        await app.StartAsync();

        try
        {
            JsonNode operation = await GetOperationAsync(app, "/unit/explicit", "get");

            await Assert.That(operation["operationId"]!.GetValue<string>())
                .IsEqualTo("ExplicitOperation");
        }
        finally
        {
            await app.StopAsync();
        }
    }

    [Test]
    public async Task MissingOperationId_UsesTagAndHandlerNameWithoutAsyncSuffix()
    {
        await using WebApplication app = BuildApplication();
        await app.StartAsync();

        try
        {
            JsonNode operation = await GetOperationAsync(app, "/unit/inferred", "get");

            await Assert.That(operation["operationId"]!.GetValue<string>())
                .IsEqualTo("System_Handler");
        }
        finally
        {
            await app.StopAsync();
        }
    }

    [Test]
    public async Task MissingTagOrHandlerMetadata_LeavesOperationIdUnset()
    {
        await using WebApplication app = BuildApplication();
        await app.StartAsync();

        try
        {
            JsonNode operation = await GetOperationAsync(app, "/unit/missing-metadata", "get");

            await Assert.That(operation["operationId"]).IsNull();
        }
        finally
        {
            await app.StopAsync();
        }
    }

    private static WebApplication BuildApplication()
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(OperationIdTransformerTests).Assembly.GetName().Name,
            EnvironmentName = "UnitTest",
        });
        builder.WebHost.UseKestrel().UseUrls("http://127.0.0.1:0");
        builder.Services.AddOpenApi(options =>
        {
            options.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi3_1;
            options.AddOperationTransformer<OperationIdTransformer>();
        });

        WebApplication app = builder.Build();
        app.MapGet("/unit/explicit", static () => "ok")
            .WithName("ExplicitOperation")
            .WithTags("System");
        app.MapGet("/unit/inferred", HandlerAsync)
            .WithTags("System");
        app.MapGet("/unit/missing-metadata", static () => "ok");
        app.MapOpenApi();
        return app;
    }

    private static async Task<JsonNode> GetOperationAsync(
        WebApplication app,
        string path,
        string method)
    {
        string address = app.Services.GetRequiredService<IServer>()
            .Features.Get<IServerAddressesFeature>()!.Addresses.Single();
        using HttpClient client = new()
        {
            BaseAddress = new Uri(address),
        };
        using HttpResponseMessage response = await client.GetAsync("/openapi/v1.json");

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        JsonNode document = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        return document["paths"]![path]![method]!;
    }

    private static Task<string> HandlerAsync()
    {
        return Task.FromResult("ok");
    }
}
