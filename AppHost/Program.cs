var builder = DistributedApplication.CreateBuilder(args);

var ollama = builder.AddOllama("ollama")
                    .AddModel("deepseek-r1");

builder.AddProject<Projects.AspireKnowledgeBase_ApiService>("apiservice")
       .WithReference(ollama);

builder.Build().Run();
