
namespace DevAgent.Api.Models;

public record CodeDiagnostic(
    string RuleId,
    string Severity,
    string Category,
    string Message,
    int Line,
    string Suggestion
);
