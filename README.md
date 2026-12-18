# QuerySense

An AI agent for case and stage data. Ask questions in plain language, give the agent a goal, or get a daily briefing.
It is one .NET 10 project (ASP.NET Core and Semantic Kernel) that also serves a React UI, so there is nothing else to host.

## What you can do

| Tab | What it does |
|---|---|
| Ask | One question, one data lookup, one answer |
| Chat | Follow-up questions with conversation memory |
| Agent | Give a goal. The agent plans, calls several functions and shows its steps |
| Briefing | A morning report the agent prepares each day. You can also generate it on demand |
| Summary | A fixed executive summary of cases, overdue items and deadlines |
| Evals | Quality checks that run real questions against the agent |
| Status | LLM provider configuration and the functions the agent can call |

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server with the stage table (`sta_stage`) and a login that can read it
- An LLM: [Ollama](https://ollama.com) running locally, or an OpenAI or Azure OpenAI account
- [Node.js 22 or later](https://nodejs.org) only if you change the UI. The built UI is already in `QuerySenseApp/wwwroot`

## Setup

### 1. Database connection

Keep secrets out of `appsettings.json`. Use user-secrets:

```powershell
cd QuerySenseApp
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=YOUR_DB;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
```

### 2. Choose an LLM

Set `Llm:Provider` in `appsettings.json` to `Ollama`, `OpenAI` or `AzureOpenAI`.

**Ollama (local, free):**
```powershell
ollama pull qwen2.5:3b
```
The defaults already point to `http://localhost:11434/v1`. To use another model, set `Llm:Ollama:ModelId`.

**OpenAI:**
```powershell
dotnet user-secrets set "Llm:Provider" "OpenAI"
dotnet user-secrets set "Llm:OpenAI:ApiKey" "sk-..."
```

**Azure OpenAI:**
```powershell
dotnet user-secrets set "Llm:Provider" "AzureOpenAI"
dotnet user-secrets set "Llm:AzureOpenAI:Endpoint" "https://YOUR-RESOURCE.openai.azure.com/"
dotnet user-secrets set "Llm:AzureOpenAI:ApiKey" "..."
dotnet user-secrets set "Llm:AzureOpenAI:DeploymentName" "gpt-4o"
```

The app starts even without credentials. Open the **Status** tab to see what is missing.

A small local model such as `qwen2.5:3b` is fast but unreliable at multi-step planning. For the Agent tab, a larger model gives much better results.

## Run

**Visual Studio:** open `QuerySenseSoln.slnx` and press F5. The IIS Express profile serves the app at `https://localhost:44376`.

**Command line:**
```powershell
dotnet run --project QuerySenseApp --launch-profile http
```
Open `http://localhost:5198`. The UI is at `/`, the API is at `/api/...`, and the API reference (Scalar) is at `/scalar` in Development.

## Settings

All settings live in `QuerySenseApp/appsettings.json`. Override any of them with user-secrets or environment variables (use `__` instead of `:` in environment variable names).

| Setting | Default | Meaning |
|---|---|---|
| `Llm:Provider` | `Ollama` | `Ollama`, `OpenAI` or `AzureOpenAI` |
| `Llm:Temperature` | `0.3` | Lower is more predictable |
| `Llm:MaxTokens` | `220` | Answer length for Ask, Chat and Summary. Raise it for longer answers |
| `Agent:MaxSteps` | `8` | Most function calls one agent run may make |
| `Agent:MaxTokens` | `900` | Answer length for agent runs and briefings |
| `Agent:Briefing:Enabled` | `true` | Turns the daily briefing on or off |
| `Agent:Briefing:RunAtUtc` | `05:00` | Time of the daily briefing, in UTC |

## Working on the UI

The React source is in `QuerySenseApp/ClientApp`.

**Hot reload while you edit:**
```powershell
cd QuerySenseApp/ClientApp
npm install
npm run dev
```
Open `http://localhost:5173`. It proxies `/api` to the .NET app, so keep the .NET app running. The proxy target is in `vite.config.js` and must match the app's HTTPS port (44376 for IIS Express).

**Update the UI the .NET app serves:**
```powershell
npm run build
```
This writes to `QuerySenseApp/wwwroot`. Restart the .NET app and hard refresh the browser (Ctrl+F5).

Release builds (`dotnet build -c Release` and `dotnet publish`) run the npm build for you, so Node must be installed on that machine. Add `-p:SkipClientBuild=true` to skip it.

## Tests and evals

**Unit and architecture tests** (no LLM, no database):
```powershell
dotnet test
```

**Agent evals** call the real LLM, so run them after changing a prompt, a model or a tool. Use the **Evals** tab, or:
```powershell
curl.exe -k -X POST "https://localhost:44376/api/evals/run?failOnError=true"
```
The `failOnError` flag returns HTTP 422 when any case fails, which suits a CI step. The cases are in `QuerySenseApp/Evals/eval-cases.json`. Edit them to match your data, for example the stage number in `by-id`.

## API

| Method and path | Purpose |
|---|---|
| `POST /api/aiagent/ask` | One-shot question |
| `POST /api/aiagent/chat` | Chat with a `conversationId` |
| `POST /api/aiagent/agent` | Multi-step agent with a step trace |
| `GET /api/aiagent/summary` | Executive summary |
| `GET /api/aiagent/status` | Provider status and available functions |
| `GET /api/aiagent/briefing/latest` | Latest daily briefing |
| `POST /api/aiagent/briefing/run` | Generate a briefing now |
| `DELETE /api/aiagent/conversations/{id}` | Clear a conversation |
| `GET /api/stages/...` | Plain stage data: `overdue`, `closed`, `upcoming-deadlines`, `all`, `statistics` |
| `GET /api/evals/cases`, `POST /api/evals/run` | List and run the evals |

`QuerySenseApp/QuerySenseApp.http` has ready-made requests for Visual Studio and VS Code.

## Deploy without Docker

```powershell
dotnet publish QuerySenseApp -c Release -o publish
```
This builds the UI and creates a self-contained folder with the app, `wwwroot` and `Evals`. Copy it to the server and run it:

```powershell
cd publish
dotnet QuerySenseApp.dll --urls http://0.0.0.0:5000
```

The server needs the [ASP.NET Core 10 runtime](https://dotnet.microsoft.com/download). Set the connection string and LLM settings with environment variables, for example `ConnectionStrings__DefaultConnection`. On Windows you can host it in IIS using the ASP.NET Core Hosting Bundle, or as a Windows service. On Linux, run it as a systemd service behind nginx. Set `ASPNETCORE_ENVIRONMENT=Production`. Scalar and OpenAPI are only mapped in Development.

## Architecture

One project with four layers. Dependencies point inward, so the business rules do not depend on EF Core, Semantic Kernel or ASP.NET.

```
QuerySenseApp/
  Domain/            Stage entity and StageRules (the business rules, defined once)
  Application/       Use cases and the interfaces they need
    Stages/  Agent/  Briefing/  Evals/
  Infrastructure/    EF Core, Semantic Kernel, stores, scheduler
    Persistence/  AI/  Memory/  Briefing/  Evals/
  Api/               Controllers and GlobalExceptionHandler
  ClientApp/         React UI (built into wwwroot)
  Evals/             eval-cases.json
QuerySenseApp.Tests/ Unit tests and architecture tests
```

| Layer | May depend on | Must not use |
|---|---|---|
| Domain | nothing | any other layer, EF Core, Semantic Kernel, ASP.NET |
| Application | Domain | Infrastructure, Api, EF Core, Semantic Kernel, ASP.NET |
| Infrastructure | Application, Domain | Api |
| Api | Application | |

The architecture tests fail if a layer imports something it should not.

**How a request flows:** the UI calls a controller. The controller calls `IStageAgentService`. In Infrastructure, `StageAgentService` runs Semantic Kernel, and the LLM chooses which `StagePlugin` function to call. The plugin calls `IStageRepository`, which queries SQL Server using the rules in `StageRules`. In agent mode the LLM can repeat this several times. `AgentLoopGuard` caps the calls at `Agent:MaxSteps` and records each step.

**Business rules** (overdue, closed, due soon, keyword match, page-size cap) are defined once in `Domain/StageRules.cs`. To change what "overdue" means, change it there and nowhere else.

## Troubleshooting

**The UI shows an old version after `npm run build`**
Stop the app completely, run `dotnet clean` and `dotnet build`, restart, and hard refresh (Ctrl+F5). Check the address bar: port 5173 is the Vite dev server, and 44376 or 5198 is the .NET app serving `wwwroot`. To check what the server returns: `curl.exe -sk https://localhost:44376/ | Select-String "assets/index"` should show the same file name as `QuerySenseApp/wwwroot/assets`.

**`npm run dev` shows HTTP 502 for API calls**
The proxy cannot reach the .NET app. Make sure it is running, and that `vite.config.js` uses the right port with `secure: false` (the dev certificate is self-signed). Restart `npm run dev` after editing the config.

**A MUI icon import cannot be resolved**
MUI 9 renamed some icons, for example `ChatBubbleOutline` is now `ChatBubbleOutlineOutlined`. Check the file name under `node_modules/@mui/icons-material`.

**The agent returns an error or an empty answer**
Open the **Status** tab. Then check that Ollama is running (`ollama list`) and that the model name matches `Llm:Ollama:ModelId`.

**Answers are very short**
`Llm:MaxTokens` is 220 by default. Raise it for Ask, Chat and Summary.

**`dotnet build` fails on the npm step**
Install Node.js, or build with `-p:SkipClientBuild=true` and refresh `wwwroot` yourself.

## Known limits

- Conversations and briefings are stored in memory. They are lost on restart and not shared between instances.
- With several instances running, each one runs its own daily briefing.
- Briefings are only written to the log. Implement `IBriefingNotifier` to send email or Teams messages.
- There is no authentication. Add sign-in before exposing the app beyond a trusted network.
- The agent is read-only. It cannot change any case data.
