

\# DevAgent – AI-Powered .NET Developer Assistant



DevAgent is an AI-powered developer assistant built with .NET 10, Roslyn, Semantic Kernel, and Ollama.



It helps developers analyze C# source code, identify common coding issues, and generate AI-assisted code reviews using a locally hosted Large Language Model (LLM).



\## Key Features



\- \*\*Static Code Analysis:\*\* Uses Microsoft Roslyn to inspect C# source code.

\- \*\*AI-Powered Code Review:\*\* Uses Semantic Kernel and Ollama (Qwen3) to provide additional code review insights.

\- \*\*Multiple Review Modes:\*\*

&#x20; - Static – Fast Roslyn-based analysis.

&#x20; - AI – Static analysis combined with AI review.

\- \*\*Structured Diagnostics:\*\* Returns rule IDs, severity, category, line number, and suggestions.

\- \*\*Swagger API:\*\* Provides an interactive interface for testing endpoints.

\- \*\*Local LLM Execution:\*\* Supports running the model locally through Ollama.



\## Technology Stack



| Technology | Purpose |

|---|---|

| C# | Programming language |

| .NET 10 | Web API framework |

| ASP.NET Core Web API | REST API |

| Microsoft Roslyn | C# code analysis |

| Microsoft Semantic Kernel | AI orchestration |

| Ollama | Local LLM runtime |

| Qwen3 8B | Language model |

| Swagger / OpenAPI | API documentation |



\## Architecture



```text

Client / Swagger

&#x20;      |

&#x20;      v

PullRequestsController

&#x20;      |

&#x20;      v

DeveloperAgent

&#x20;      |

&#x20;      +----------------------+

&#x20;      |                      |

&#x20;      v                      v

Roslyn Code Analysis    Semantic Kernel

&#x20;                             |

&#x20;                             v

&#x20;                          Ollama

&#x20;                             |

&#x20;                             v

&#x20;                          Qwen3 8B

&#x20;      |                      |

&#x20;      +----------+-----------+

&#x20;                 |

&#x20;                 v

&#x20;          Review Response

```



\## Static Analysis Rules



Currently implemented rules:



| Rule ID | Category | Description |

|---|---|---|

| DEV001 | Async | Detects potential async blocking through `.Result` |

| DEV002 | Async | Detects synchronous blocking through `.Wait()` |

| DEV003 | Async | Detects `async void` methods |



\## Getting Started



\### Prerequisites



\- Visual Studio 2026

\- .NET 10 SDK

\- Ollama

\- Qwen3 8B model (for AI review mode)



\### 1. Clone the repository



```bash

git clone https://github.com/VishKapare10/DevAgent.git

cd DevAgent

```



\### 2. Install and run Ollama



Download Ollama from:



https://ollama.com/



Pull the Qwen3 model:



```bash

ollama pull qwen3:8b

```



Start Ollama if it is not already running.



\### 3. Configure the application



Check `DevAgent.Api/appsettings.json`:



```json

{

&#x20; "Ollama": {

&#x20;   "Endpoint": "http://localhost:11434/v1",

&#x20;   "ModelId": "qwen3:8b"

&#x20; }

}

```



\### 4. Run the application



From the repository root:



```bash

dotnet restore

dotnet run --project DevAgent.Api

```



Open the Swagger URL displayed in the application output.



\## API Usage



\### Endpoint



```http

POST /api/PullRequests/review

Content-Type: application/json

```



\### Request – Static Review



```json

{

&#x20; "sourceCode": "public class Sample { public void Test() { var result = Task.Delay(100).Result; } }",

&#x20; "reviewMode": "Static"

}

```



\### Request – AI Review



```json

{

&#x20; "sourceCode": "public class Sample { public void Test() { var result = Task.Delay(100).Result; } }",

&#x20; "reviewMode": "AI"

}

```



\### Example Response



```json

{

&#x20; "status": "Success",

&#x20; "reviewMode": "Static",

&#x20; "diagnostics": \[

&#x20;   {

&#x20;     "ruleId": "DEV001",

&#x20;     "severity": "Warning",

&#x20;     "category": "Async",

&#x20;     "message": "Potential async blocking through .Result.",

&#x20;     "line": 1,

&#x20;     "suggestion": "Use await instead of .Result."

&#x20;   }

&#x20; ],

&#x20; "aiReview": null

}

```



\## Project Structure



```text

DevAgent

├── DevAgent.Api

│   ├── Controllers

│   │   └── PullRequestsController.cs

│   ├── Models

│   │   └── CodeDiagnostic.cs

│   ├── Plugins

│   │   └── CodeAnalysisPlugin.cs

│   ├── Services

│   │   └── DeveloperAgent.cs

│   ├── Program.cs

│   └── appsettings.json

├── DevAgent.slnx

└── README.md

```



\## Current Limitations



\- AI review performance depends on local hardware and model size.

\- The current implementation focuses on C# source-code analysis.

\- GitHub Pull Request integration is a future enhancement; the current review endpoint accepts source code directly.



\## Roadmap



\- \[ ] Expand Roslyn rules for additional C# code-quality issues.

\- \[ ] Improve diagnostic accuracy and reduce false positives.

\- \[ ] Add unit testing with xUnit.

\- \[ ] Add GitHub Pull Request integration.

\- \[ ] Add support for Azure OpenAI.

\- \[ ] Add CI/CD using GitHub Actions.

\- \[ ] Improve AI review performance and response handling.



\## Author



\*\*Vishwambhar Kapare\*\*



GitHub: https://github.com/VishKapare10



