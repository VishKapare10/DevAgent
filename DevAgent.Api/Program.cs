
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using DevAgent.Api.Plugins;
using DevAgent.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Read Ollama configuration
var endpoint = builder.Configuration["Ollama:Endpoint"]
    ?? throw new InvalidOperationException("Ollama endpoint missing.");

var modelId = builder.Configuration["Ollama:ModelId"]
    ?? throw new InvalidOperationException("Ollama model ID missing.");

// Register Semantic Kernel
builder.Services.AddSingleton<Kernel>(_ =>
{
    var kernelBuilder = Kernel.CreateBuilder();

#pragma warning disable SKEXP0010

    var httpClient = new HttpClient
    {
        Timeout = TimeSpan.FromMinutes(5)
    };

    kernelBuilder.AddOpenAIChatCompletion(
        modelId: modelId,
        apiKey: "ollama",
        endpoint: new Uri(endpoint),
        httpClient: httpClient);

#pragma warning restore SKEXP0010

    // Register Code Analysis Plugin
    kernelBuilder.Plugins.AddFromType<CodeAnalysisPlugin>(
        pluginName: "CodeAnalysisPlugin");

    return kernelBuilder.Build();
});

// Register Developer Agent
builder.Services.AddScoped<DeveloperAgent>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
