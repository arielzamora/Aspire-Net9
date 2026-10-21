var builder = DistributedApplication.CreateBuilder(args);

var ollama = builder.AddOllama("ollama")
                    .AddModel("deepseek-r1");

var apiService = builder.AddProject("apiservice", "../ApiService/AspireKnowledgeBase.ApiService.csproj")
                        .WithReference(ollama, connectionName: "ollama");

builder.AddNpmApp("web", "../web")
       .WithReference(apiService)
       .WithHttpEndpoint(targetPort: 4200, name: "angular")
       .PublishAsDockerFile();

builder.Build().Run();
