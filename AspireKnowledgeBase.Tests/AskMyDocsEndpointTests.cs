using System.Net;
using System.Net.Http.Json;
using System.Text;
using Xunit;
using AspireKnowledgeBase.ApiService;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace AspireKnowledgeBase.Tests;

public class AskMyDocsEndpointTests : IDisposable
{
    private readonly string _dataDirectory;
    private readonly FakeLlmClient _llm = new();
    private readonly CapturingLoggerProvider _logs = new();

    public AskMyDocsEndpointTests()
    {
        _dataDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(_dataDirectory);
        File.WriteAllText(Path.Combine(_dataDirectory, "doc.txt"), "El cielo es azul.");
    }

    public void Dispose() => Directory.Delete(_dataDirectory, true);

    private HttpClient CreateClient(int? numCtx = null)
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            if (numCtx is not null)
            {
                builder.UseSetting("Ollama:NumCtx", numCtx.Value.ToString());
            }

            builder.ConfigureLogging(logging => logging.AddProvider(_logs));
            builder.ConfigureTestServices(services =>
            {
                services.AddSingleton(new FileContextPlugin(_dataDirectory));
                services.AddSingleton<ILlmClient>(_llm);
            });
        });
        return factory.CreateClient();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Post_ReturnsBadRequest_WhenQuestionIsEmpty(string? question)
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/ask-my-docs", new { question });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Question", problem!.Errors.Keys);
        Assert.Null(_llm.LastPrompt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("{ esto no es json")]
    public async Task Post_ReturnsBadRequest_WhenBodyIsMissingOrMalformed(string body)
    {
        var client = CreateClient();

        var response = await client.PostAsync("/ask-my-docs",
            new StringContent(body, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Null(_llm.LastPrompt);
    }

    [Fact]
    public async Task Post_ReturnsAnswer_AndSendsDelimitedPromptToModel()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/ask-my-docs", new { question = "¿De qué color es el cielo?" });

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<AskResponse>();
        Assert.Equal(FakeLlmClient.Answer, body!.Answer);

        Assert.NotNull(_llm.LastPrompt);
        Assert.Contains("<documentos>", _llm.LastPrompt);
        Assert.Contains("El cielo es azul.", _llm.LastPrompt);
        Assert.Contains("Pregunta: ¿De qué color es el cielo?", _llm.LastPrompt);
    }

    [Fact]
    public async Task Post_LogsWarning_WhenPromptExceedsNumCtx()
    {
        var client = CreateClient(numCtx: 10);

        var response = await client.PostAsJsonAsync("/ask-my-docs", new { question = "pregunta" });

        response.EnsureSuccessStatusCode();
        Assert.Contains(_logs.Entries, e => e.Level == LogLevel.Warning && e.Message.Contains("num_ctx=10"));
    }

    [Fact]
    public async Task Post_DoesNotLogWarning_WhenPromptFitsInNumCtx()
    {
        var client = CreateClient(numCtx: 100_000);

        var response = await client.PostAsJsonAsync("/ask-my-docs", new { question = "pregunta" });

        response.EnsureSuccessStatusCode();
        Assert.DoesNotContain(_logs.Entries, e => e.Level == LogLevel.Warning && e.Message.Contains("num_ctx"));
    }

    private sealed class FakeLlmClient : ILlmClient
    {
        public const string Answer = "<think>razonamiento</think>Es azul.";

        public string? LastPrompt { get; private set; }

        public Task<string> AskAsync(string prompt, CancellationToken cancellationToken)
        {
            LastPrompt = prompt;
            return Task.FromResult(Answer);
        }
    }

    private sealed class CapturingLoggerProvider : ILoggerProvider
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public ILogger CreateLogger(string categoryName) => new CapturingLogger(this);

        public void Dispose() { }

        private sealed class CapturingLogger(CapturingLoggerProvider provider) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                lock (provider.Entries)
                {
                    provider.Entries.Add((logLevel, formatter(state, exception)));
                }
            }
        }
    }
}
