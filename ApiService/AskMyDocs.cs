using Microsoft.Extensions.Options;

namespace AspireKnowledgeBase.ApiService;

public record AskRequest(string? Question);

public record AskResponse(string Answer);

public static class AskMyDocsEndpoint
{
    public static async Task<IResult> HandleAsync(
        AskRequest request,
        FileContextPlugin plugin,
        ILlmClient llm,
        IOptions<OllamaOptions> options,
        ILoggerFactory loggerFactory,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Question))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(AskRequest.Question)] = ["La pregunta no puede estar vacía."]
            });
        }

        var context = plugin.ReadFilesContext();
        var prompt = PromptBuilder.Build(context, request.Question.Trim());

        var estimatedTokens = PromptBuilder.EstimateTokens(prompt);
        var numCtx = options.Value.NumCtx;
        if (estimatedTokens > numCtx)
        {
            loggerFactory.CreateLogger(typeof(AskMyDocsEndpoint)).LogWarning(
                "El prompt (~{EstimatedTokens} tokens estimados) supera la ventana de contexto configurada (num_ctx={NumCtx}). Ollama va a truncar el contexto de los documentos.",
                estimatedTokens, numCtx);
        }

        var answer = await llm.AskAsync(prompt, cancellationToken);
        return Results.Ok(new AskResponse(answer));
    }
}
