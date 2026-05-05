using Microsoft.SemanticKernel;
using OllamaSharp;
using AspireKnowledgeBase.ApiService;
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateBuilder(args);

// builder.AddServiceDefaults(); // ServiceDefaults Extensions no está en este proyecto base

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var endpoint = builder.Configuration.GetConnectionString("ollama") ?? "http://localhost:11434";
var ollamaClient = new OllamaApiClient(endpoint, "deepseek-r1");

builder.Services.AddKernel();
var dataPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "netAspire_Data"));
builder.Services.AddSingleton(new FileContextPlugin(dataPath));

var app = builder.Build();

app.UseExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/ask-my-docs", async (string question, Kernel kernel, FileContextPlugin plugin) =>
{
    var context = plugin.ReadFilesContext();
    var prompt = $"Usa el siguiente contexto para responder a la pregunta:\n\n{context}\n\nPregunta: {question}";
    
    var chat = new Chat(ollamaClient);
    var answer = string.Empty;
    await foreach (var chunk in chat.SendAsync(prompt))
    {
        answer += chunk;
    }
    
    return Results.Ok(new { Answer = answer });
});

// app.MapDefaultEndpoints();

app.Run();
