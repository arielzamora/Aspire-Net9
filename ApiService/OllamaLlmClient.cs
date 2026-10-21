using System.Text;
using Microsoft.Extensions.Options;
using OllamaSharp;
using OllamaSharp.Models;

namespace AspireKnowledgeBase.ApiService;

public sealed class OllamaOptions
{
    public const string SectionName = "Ollama";

    public string Model { get; set; } = "deepseek-r1";

    // Ollama usa por defecto una ventana chica (2048/4096 según la versión) y trunca en silencio.
    public int NumCtx { get; set; } = 8192;
}

public sealed record OllamaConnection(Uri Endpoint, string? Model)
{
    public static readonly Uri DefaultEndpoint = new("http://localhost:11434");

    // Acepta el formato que inyecta Aspire ("Endpoint=http://...;Model=deepseek-r1")
    // o una URL directa (ejecución manual). Sin valor, usa Ollama en localhost:11434.
    public static OllamaConnection Parse(string? connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            return new(DefaultEndpoint, null);
        }

        if (Uri.TryCreate(connectionString, UriKind.Absolute, out var uri))
        {
            return new(uri, null);
        }

        var builder = new System.Data.Common.DbConnectionStringBuilder { ConnectionString = connectionString };
        var endpoint = builder.TryGetValue("Endpoint", out var e) ? new Uri(e.ToString()!) : DefaultEndpoint;
        var model = builder.TryGetValue("Model", out var m) ? m.ToString() : null;
        return new(endpoint, model);
    }
}

public interface ILlmClient
{
    Task<string> AskAsync(string prompt, CancellationToken cancellationToken);
}

public sealed class OllamaLlmClient(IOllamaApiClient client, IOptions<OllamaOptions> options) : ILlmClient
{
    public async Task<string> AskAsync(string prompt, CancellationToken cancellationToken)
    {
        var chat = new Chat(client)
        {
            Options = new RequestOptions { NumCtx = options.Value.NumCtx }
        };

        var answer = new StringBuilder();
        await foreach (var chunk in chat.SendAsync(prompt, cancellationToken))
        {
            answer.Append(chunk);
        }
        return answer.ToString();
    }
}
