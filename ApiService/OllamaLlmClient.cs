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
