using System.Text.Json.Nodes;

namespace ApiTest;

public sealed class OpenApiOperationIdTests
{
    [Test]
    public async Task Operations_HaveUniqueOperationIds()
    {
        using HttpClient client = (GlobalHooks.App ?? throw new InvalidOperationException("AppHost is not running."))
            .CreateHttpClient("ApiService");
        using HttpResponseMessage response = await client.GetAsync("/openapi/v1.json");
        response.EnsureSuccessStatusCode();

        JsonNode document = JsonNode.Parse(await response.Content.ReadAsStringAsync())!;
        HashSet<string> operationIds = new(StringComparer.Ordinal);
        int operationCount = 0;
        foreach (KeyValuePair<string, JsonNode?> path in document["paths"]!.AsObject())
        {
            foreach (KeyValuePair<string, JsonNode?> operation in path.Value!.AsObject())
            {
                if (operation.Value is not JsonObject details || details["responses"] is null)
                {
                    continue;
                }

                operationCount++;
                string? id = details["operationId"]?.GetValue<string>();
                await Assert.That(string.IsNullOrWhiteSpace(id)).IsFalse();
                await Assert.That(operationIds.Add(id!)).IsTrue();
            }
        }

        await Assert.That(operationCount).IsGreaterThan(0);
    }
}
