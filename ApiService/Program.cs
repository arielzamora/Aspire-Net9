using OllamaSharp;
using AspireKnowledgeBase.ApiService;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<OllamaOptions>(builder.Configuration.GetSection(OllamaOptions.SectionName));

var ollamaConnection = OllamaConnection.Parse(builder.Configuration.GetConnectionString("ollama"));
builder.Services.AddSingleton<IOllamaApiClient>(sp =>
    new OllamaApiClient(ollamaConnection.Endpoint,
        ollamaConnection.Model ?? sp.GetRequiredService<IOptions<OllamaOptions>>().Value.Model));
builder.Services.AddSingleton<ILlmClient, OllamaLlmClient>();

var dataPath = Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "netAspire_Data"));
builder.Services.AddSingleton(new FileContextPlugin(dataPath));

var app = builder.Build();

// Body ausente o JSON inválido son errores del cliente: 400 en vez de 500.
app.UseExceptionHandler(new ExceptionHandlerOptions
{
    StatusCodeSelector = ex => ex is BadHttpRequestException badRequest
        ? badRequest.StatusCode
        : StatusCodes.Status500InternalServerError
});
app.UseSwagger();
app.UseSwaggerUI();

app.MapPost("/ask-my-docs", AskMyDocsEndpoint.HandleAsync);

app.MapDefaultEndpoints();

app.Run();

// Expuesto para WebApplicationFactory en los tests de integración.
public partial class Program;
