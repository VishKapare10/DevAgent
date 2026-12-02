
using DevAgent.Api.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.SemanticKernel;
using System.ComponentModel;
using System.Text.Json;

namespace DevAgent.Api.Plugins;

public class CodeAnalysisPlugin
{
    [KernelFunction("analyze_code")]
    [Description("Analyzes C# source code and returns structured diagnostics.")]
    public string AnalyzeCode(
        [Description("C# source code to analyze")]
        string sourceCode)
    {
        var diagnostics = new List<CodeDiagnostic>();

        var syntaxTree = CSharpSyntaxTree.ParseText(sourceCode);
        var root = syntaxTree.GetRoot();

        // DEV001: Detect .Result
        var resultAccesses = root.DescendantNodes()
            .OfType<MemberAccessExpressionSyntax>()
            .Where(x => x.Name.Identifier.Text == "Result");

        foreach (var access in resultAccesses)
        {
            diagnostics.Add(new CodeDiagnostic(
                "DEV001",
                "Warning",
                "Async",
                "Potential async blocking through .Result.",
                GetLine(access),
                "Use await instead of .Result."
            ));
        }

        // DEV002: Detect .Wait()
        var waitCalls = root.DescendantNodes()
            .OfType<InvocationExpressionSyntax>()
            .Where(x =>
                x.Expression is MemberAccessExpressionSyntax member &&
                member.Name.Identifier.Text == "Wait");

        foreach (var call in waitCalls)
        {
            diagnostics.Add(new CodeDiagnostic(
                "DEV002",
                "Warning",
                "Async",
                "Potential synchronous blocking through .Wait().",
                GetLine(call),
                "Use await instead of Wait()."
            ));
        }

        // DEV003: Detect async void
        var asyncVoidMethods = root.DescendantNodes()
            .OfType<MethodDeclarationSyntax>()
            .Where(method =>
                method.Modifiers.Any(SyntaxKind.AsyncKeyword) &&
                method.ReturnType is PredefinedTypeSyntax type &&
                type.Keyword.IsKind(SyntaxKind.VoidKeyword));

        foreach (var method in asyncVoidMethods)
        {
            diagnostics.Add(new CodeDiagnostic(
                "DEV003",
                "Warning",
                "Async",
                $"Avoid async void in method '{method.Identifier.Text}'.",
                GetLine(method),
                "Use async Task instead, except for event handlers."
            ));
        }

        return JsonSerializer.Serialize(diagnostics);
    }

    private static int GetLine(SyntaxNode node)
    {
        return node.GetLocation()
            .GetLineSpan()
            .StartLinePosition.Line + 1;
    }
}
