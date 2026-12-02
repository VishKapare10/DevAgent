# DevAgent
[![DevAgent CI](https://img.shields.io/github/actions/workflow/status/VishKapare10/DevAgent/dotnet-ci.yml?branch=main&label=DevAgent%20CI)](https://github.com/VishKapare10/DevAgent/actions/workflows/dotnet-ci.yml)
# DevAgent – AI-Powered .NET Developer Assistant

<p align="center">
  <strong>Intelligent C# Code Analysis and AI-Assisted Code Reviews</strong>
</p>

<p align="center">
  Built with .NET 10 | Roslyn | Semantic Kernel | Ollama | Qwen3
</p>

---

## Overview

**DevAgent** is an AI-powered developer assistant designed to analyze C# source code, identify common coding issues, and generate AI-assisted code reviews.

It combines Microsoft's Roslyn compiler platform for static code analysis with Semantic Kernel and a locally hosted Large Language Model (LLM) through Ollama.

The goal is to help developers improve code quality, identify potential issues, and accelerate code review workflows.

## Features

- **Static Code Analysis:** Analyze C# source code using Microsoft Roslyn.
- **AI-Assisted Code Review:** Generate additional code review insights using Qwen3.
- **Multiple Review Modes:**
  - `Static` – Fast Roslyn-based analysis.
  - `AI` – Static analysis combined with AI review.
- **Structured Diagnostics:** Includes rule ID, severity, category, message, line number, and suggested fix.
- **Local LLM Integration:** Run AI reviews locally using Ollama.
- **REST API:** Expose code review functionality through ASP.NET Core Web API.
- **Swagger Integration:** Test API endpoints interactively.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application framework |
| ASP.NET Core Web API | REST API |
| Microsoft Roslyn | C# syntax analysis |
| Microsoft Semantic Kernel | AI orchestration |
| Ollama | Local LLM runtime |
| Qwen3 8B | Language model |
| Swagger / OpenAPI | API documentation |

## Architecture

```mermaid
flowchart TD
    A[Client / Swagger] --> B[PullRequestsController]
    B --> C[DeveloperAgent]
    C --> D[Roslyn Code Analysis]
    C --> E[Semantic Kernel]
    E --> F[Ollama]
    F --> G[Qwen3 8B]
    D --> H[Review Response]
    G --> H
```

## Static Analysis Rules

The current implementation includes the following custom Roslyn-based rules:

| Rule ID | Category | Description |
|---|---|---|
| DEV001 | Async | Detects potential async blocking through `.Result` |
| DEV002 | Async | Detects synchronous blocking through `.Wait()` |
| DEV003 | Async | Detects `async void` methods |

## Getting Started

### Prerequisites

- Visual Studio 2026
- .NET 10 SDK
- Ollama
- Qwen3 8B model (required for AI review mode)

### 1. Clone the Repository

```bash
git clone https://github.com/VishKapare10/DevAgent.git
cd DevAgent
```

### 2. Install Ollama

Download and install Ollama:

https://ollama.com/

Pull the Qwen3 model:

```bash
ollama pull qwen3:8b
```

Ensure Ollama is running locally.

### 3. Configure the Application

Open:

`DevAgent.Api/appsettings.json`

Configure the Ollama connection:

```json
{
  "Ollama": {
    "Endpoint": "http://localhost:11434/v1",
    "ModelId": "qwen3:8b"
  }
}
```

### 4. Build and Run

From the repository root:

```bash
dotnet restore
dotnet build
dotnet run --project DevAgent.Api/DevAgent.Api.csproj
```

Open the Swagger URL displayed in the application console.

## API Documentation

### Code Review Endpoint

| Property | Value |
|---|---|
| HTTP Method | POST |
| Endpoint | `/api/PullRequests/review` |
| Content-Type | `application/json` |

### Static Code Review

**Request:**

```json
{
  "sourceCode": "public class Sample { public void Test() { var result = Task.Delay(100).Result; } }",
  "reviewMode": "Static"
}
```

### AI-Assisted Code Review

**Request:**

```json
{
  "sourceCode": "public class Sample { public void Test() { var result = Task.Delay(100).Result; } }",
  "reviewMode": "AI"
}
```

### Sample Response

```json
{
  "status": "Success",
  "reviewMode": "Static",
  "diagnostics": [
    {
      "ruleId": "DEV001",
      "severity": "Warning",
      "category": "Async",
      "message": "Potential async blocking through .Result.",
      "line": 1,
      "suggestion": "Use await instead of .Result."
    }
  ],
  "aiReview": null
}
```

## Project Structure

```text
DevAgent/
│
├── DevAgent.Api/
│   ├── Controllers/
│   │   └── PullRequestsController.cs
│   │
│   ├── Models/
│   │   └── CodeDiagnostic.cs
│   │
│   ├── Plugins/
│   │   └── CodeAnalysisPlugin.cs
│   │
│   ├── Services/
│   │   └── DeveloperAgent.cs
│   │
│   ├── Properties/
│   │   └── launchSettings.json
│   │
│   ├── Program.cs
│   ├── appsettings.json
│   └── DevAgent.Api.csproj
│
├── DevAgent.slnx
├── .gitignore
└── README.md
```

## Current Limitations

- AI review performance depends on the local hardware and selected model.
- Static analysis currently implements a focused set of custom rules.
- The API accepts source code directly; automatic GitHub Pull Request integration is not implemented yet.

## Roadmap

- [ ] Expand Roslyn-based code analysis rules.
- [ ] Improve diagnostic accuracy and reduce false positives.
- [ ] Add unit testing using xUnit.
- [ ] Integrate GitHub Pull Requests.
- [ ] Add Azure OpenAI support.
- [ ] Implement CI/CD using GitHub Actions.
- [ ] Improve AI review performance and response handling.

## Author

**Vishwambhar Kapare**

- GitHub: [VishKapare10](https://github.com/VishKapare10)
- Project: [DevAgent](https://github.com/VishKapare10/DevAgent)

---

<p align="center">
  Built with C# and .NET, exploring practical applications of AI in software engineering.
</p>
