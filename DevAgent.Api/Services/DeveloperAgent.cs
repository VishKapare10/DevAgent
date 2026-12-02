
using DevAgent.Api.Models;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using System.Text.Json;

namespace DevAgent.Api.Services;

public class DeveloperAgent
{
    private readonly Kernel _kernel;
    private readonly ILogger<DeveloperAgent> _logger;

    public DeveloperAgent(
        Kernel kernel,
        ILogger<DeveloperAgent> logger)
    {
        _kernel = kernel;
        _logger = logger;
    }

    // Fast mode: Roslyn analysis only.
    public async Task<List<CodeDiagnostic>> AnalyzeCodeAsync(
        string sourceCode)
    {
        if (string.IsNullOrWhiteSpace(sourceCode))
        {
            throw new ArgumentException(
                "Source code cannot be empty.",
                nameof(sourceCode));
        }

        var plugin = _kernel.Plugins["CodeAnalysisPlugin"];

        var analysisResult = await _kernel.InvokeAsync(
            plugin["analyze_code"],
            new KernelArguments
            {
                ["sourceCode"] = sourceCode
            });

        var staticFindings = analysisResult.ToString();

        _logger.LogInformation(
            "Roslyn analysis completed.");

        return JsonSerializer.Deserialize<List<CodeDiagnostic>>(
            staticFindings,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<CodeDiagnostic>();
    }

    // AI mode: Roslyn findings + Qwen3 review.
    public async Task<string> GenerateAiReviewAsync(
        string sourceCode,
        List<CodeDiagnostic> diagnostics)
    {
        if (string.IsNullOrWhiteSpace(sourceCode))
        {
            throw new ArgumentException(
                "Source code cannot be empty.",
                nameof(sourceCode));
        }

        var findingsJson = JsonSerializer.Serialize(diagnostics);

        var prompt = $$"""
        /no_think

        You are a senior .NET code reviewer.

        Analyze the supplied C# source code carefully.

        STRICT REVIEW RULES:
        1. Report only issues supported by the actual source code.
        2. Never assume missing code or method implementations.
        3. Do not invent bugs, method signatures, or runtime behavior.
        4. Do not repeat findings already reported by Roslyn.
        5. Clearly distinguish confirmed issues from potential risks.
        6. If there are no additional issues, say so.
        7. Keep recommendations practical and concise.

        Return your response using these sections:

        ### Additional Findings
        For each finding include:
        - Title
        - Severity: Critical, High, Medium, or Low
        - Confidence: High, Medium, or Low
        - Evidence: Exact code or behavior supporting the finding
        - Recommendation

        ### Overall Assessment
        Provide a short assessment of the code quality.

        Roslyn Findings:
        {{findingsJson}}

        C# Source Code:
        {{sourceCode}}
        """;

        var settings = new OpenAIPromptExecutionSettings
        {
            Temperature = 0.1,
            MaxTokens = 200
        };

        _logger.LogInformation(
            "Starting AI-assisted code review.");

        var result = await _kernel.InvokePromptAsync(
            prompt,
            new KernelArguments(settings));

        var review = result.ToString();

        _logger.LogInformation(
            "AI review completed. Response length: {Length}",
            review.Length);

        return review;
    }
}
