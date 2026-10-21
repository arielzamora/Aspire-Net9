using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;
using AspireKnowledgeBase.ApiService;
using Microsoft.Extensions.Options;
using OllamaSharp;

namespace AspireKnowledgeBase.Tests;

public class OllamaLlmClientTests
{
    [Fact]
    public async Task AskAsync_SendsConfiguredNumCtx_AndConcatenatesStreamedChunks()
    {
        var handler = new StubOllamaHandler(
            """{"model":"deepseek-r1","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"Hola "},"done":false}""",
            """{"model":"deepseek-r1","created_at":"2026-01-01T00:00:00Z","message":{"role":"assistant","content":"mundo"},"done":true}""");
        var ollama = new OllamaApiClient(new HttpClient(handler) { BaseAddress = new Uri("http://localhost:11434") }, "deepseek-r1");
        var client = new OllamaLlmClient(ollama, Options.Create(new OllamaOptions { NumCtx = 12345 }));

        var answer = await client.AskAsync("prompt de prueba", CancellationToken.None);

        Assert.Equal("Hola mundo", answer);

        using var request = JsonDocument.Parse(handler.LastRequestBody!);
        Assert.Equal(12345, request.RootElement.GetProperty("options").GetProperty("num_ctx").GetInt32());
        Assert.Equal("deepseek-r1", request.RootElement.GetProperty("model").GetString());
    }

    private sealed class StubOllamaHandler(params string[] ndjsonLines) : HttpMessageHandler
    {
        public string? LastRequestBody { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            LastRequestBody = await request.Content!.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(string.Join("\n", ndjsonLines), Encoding.UTF8, "application/x-ndjson")
            };
        }
    }
}

public class OllamaConnectionTests
{
    [Fact]
    public void Parse_ReadsEndpointAndModel_FromAspireConnectionString()
    {
        var connection = OllamaConnection.Parse("Endpoint=http://localhost:54321;Model=deepseek-r1");

        Assert.Equal(new Uri("http://localhost:54321"), connection.Endpoint);
        Assert.Equal("deepseek-r1", connection.Model);
    }

    [Fact]
    public void Parse_AcceptsPlainUrl()
    {
        var connection = OllamaConnection.Parse("http://ollama:11434");

        Assert.Equal(new Uri("http://ollama:11434"), connection.Endpoint);
        Assert.Null(connection.Model);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void Parse_FallsBackToLocalhost_WhenMissing(string? connectionString)
    {
        var connection = OllamaConnection.Parse(connectionString);

        Assert.Equal(OllamaConnection.DefaultEndpoint, connection.Endpoint);
        Assert.Null(connection.Model);
    }
}
