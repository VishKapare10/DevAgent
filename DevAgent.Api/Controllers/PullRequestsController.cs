
using DevAgent.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace DevAgent.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PullRequestsController : ControllerBase
{
    private readonly DeveloperAgent _agent;

    public PullRequestsController(DeveloperAgent agent)
    {
        _agent = agent;
    }

    [HttpPost("review")]
    public async Task<IActionResult> Review(
        [FromBody] ReviewRequest request)
    {
        if (request is null ||
            string.IsNullOrWhiteSpace(request.SourceCode))
        {
            return BadRequest(new
            {
                Status = "Error",
                Message = "Source code is required."
            });
        }

        var reviewMode = request.ReviewMode?.Trim();

        if (!string.Equals(reviewMode, "Static",
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(reviewMode, "AI",
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                Status = "Error",
                Message = "ReviewMode must be Static or AI."
            });
        }

        // Always run Roslyn analysis first.
        var diagnostics = await _agent.AnalyzeCodeAsync(
            request.SourceCode);

        // AI review is optional.
        string? aiReview = null;

        if (string.Equals(reviewMode, "AI",
                StringComparison.OrdinalIgnoreCase))
        {
            aiReview = await _agent.GenerateAiReviewAsync(
                request.SourceCode,
                diagnostics);
        }

        return Ok(new
        {
            Status = "Success",
            ReviewMode = reviewMode,
            Diagnostics = diagnostics,
            AiReview = aiReview
        });
    }
}

public record ReviewRequest(
    string SourceCode,
    string ReviewMode = "Static");
