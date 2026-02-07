# SpecFlow AI

SpecFlow AI is a multi-agent AI-powered software specification generation platform. When users submit a product idea, 5 specialized AI agents (Product Manager, Tech Lead, QA Engineer, Risk Analyst, Refiner) work sequentially to produce a comprehensive specification document. The platform automatically generates PRD (Product Requirements Document), Epics, User Stories, Acceptance Criteria, QA reports, and decision logs while visualizing quality metrics.

## Purpose

Automating and standardizing the software specification process — one of the most critical phases of software development. SpecFlow AI takes a product idea and transforms it into structured, testable, and actionable specifications. At each stage, a different AI agent simulates an expert role, providing a multi-perspective evaluation of the specification.

## Architecture

The project follows **Clean Architecture** principles with a 4-layer backend design:

```
┌─────────────────────────────────────────────┐
│              Frontend (React SPA)            │
│         React 19 · TypeScript · Vite 7       │
│          Tailwind CSS 4 · Recharts 3         │
├─────────────────────────────────────────────┤
│              API Layer (ASP.NET Core)        │
│     12 Controllers · JWT Auth · Validators   │
│      Hangfire · Serilog · CORS · Cache       │
├─────────────────────────────────────────────┤
│            Application Layer                 │
│    5 AI Agents · Pipeline Orchestrator       │
│   DTOs · Mapping · LLM Abstraction          │
├─────────────────────────────────────────────┤
│           Infrastructure Layer               │
│   EF Core · SQL Server · OpenAI Client       │
│     Auth Service · Metrics Service           │
├─────────────────────────────────────────────┤
│              Domain Layer                    │
│    11 Entities · 3 Enums · Business Rules    │
└─────────────────────────────────────────────┘
```

## Tech Stack

### Backend

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET | 8.0 | Application framework |
| ASP.NET Core | 8.0 | REST API server |
| Entity Framework Core | 8.0.10 | ORM and database management |
| SQL Server | - | Relational database |
| FluentValidation | 11.x | Request validation |
| BCrypt.Net-Next | - | Password hashing |
| JWT Bearer | - | Token-based authentication |
| Hangfire | 1.8.x | Background job scheduler |
| Serilog | - | Structured logging |
| xUnit | - | Unit testing framework |
| Moq | - | Mocking library |
| FluentAssertions | - | Test assertion library |

### Frontend

| Technology | Version | Purpose |
|-----------|---------|---------|
| React | 19.2 | UI component library |
| TypeScript | 5.7 | Type-safe JavaScript |
| Vite | 7.2 | Build tool and dev server |
| Tailwind CSS | 4.1 | Utility-first CSS framework |
| React Router DOM | 7.13 | Client-side routing |
| Axios | 1.13 | HTTP client with JWT interceptor |
| Recharts | 3.7 | Charts and data visualization |

### AI Integration

| Technology | Purpose |
|-----------|---------|
| OpenAI API (GPT-4.1-mini) | LLM-based specification generation |
| Multi-Agent Pipeline | Sequential 5-agent processing pipeline |
| Stub LLM Client | Mock client for development/testing |

## Multi-Agent AI Architecture

At the core of SpecFlow AI is a pipeline where 5 agents execute sequentially:

```
User Idea
    │
    ▼
┌─────────────────┐
│ Product Manager  │  → Generates PRD (Product Requirements Document)
└────────┬────────┘
         ▼
┌─────────────────┐
│   Tech Lead     │  → Produces technical design document
└────────┬────────┘
         ▼
┌─────────────────┐
│   QA Engineer   │  → Creates QA plan and test scenarios
└────────┬────────┘
         ▼
┌─────────────────┐
│  Risk Analyst   │  → Performs risk assessment
└────────┬────────┘
         ▼
┌─────────────────┐
│    Refiner      │  → Validates and refines all outputs
└────────┬────────┘
         ▼
  Final Specification
  (PRD + Epics + Stories + ACs)
```

Each agent makes an independent LLM call to generate an evaluation in its area of expertise. The `AgentPipelineOrchestrator` executes agents sequentially, passing each step's output as context to the next agent.

## API Endpoints

### Authentication
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and receive JWT token |

### Project Management
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/projects` | List projects (paginated) |
| GET | `/api/projects/{id}` | Get project details |
| POST | `/api/projects` | Create a new project |
| PUT | `/api/projects/{id}` | Update a project |
| DELETE | `/api/projects/{id}` | Delete a project |

### Specification Generation
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/spec/generate` | Generate specification with AI |

### Epics, Stories, Acceptance Criteria
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/epics/project/{projectId}` | Get project epics |
| GET | `/api/stories/epic/{epicId}` | Get epic stories |
| GET | `/api/acceptancecriteria/story/{storyId}` | Get story acceptance criteria |
| PATCH | `/api/acceptancecriteria/{id}/toggle` | Toggle acceptance criteria status |

### Metrics, Reports and Logs
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/metrics/{projectId}` | Quality metrics |
| GET | `/api/qareports/project/{projectId}` | QA reports |
| GET | `/api/agentoutputs/project/{projectId}` | Agent outputs |
| GET | `/api/decisionlogs/project/{projectId}` | Decision logs |
| GET | `/api/prds/project/{projectId}` | PRD documents |

## Frontend Pages

| Page | Route | Description |
|------|-------|-------------|
| Login | `/login` | User login screen |
| Register | `/register` | New account creation |
| Dashboard | `/dashboard` | Project list and overview |
| New Project | `/projects/new` | Project creation + AI spec generation |
| Project Detail | `/projects/:id` | PRD, Epics, and Stories |
| Metrics | `/projects/:id/metrics` | Quality metrics with radar and bar charts |
| QA Reports | `/projects/:id/qa` | QA test reports |
| Agent Outputs | `/projects/:id/agents` | AI agent pipeline timeline |
| Decision Log | `/projects/:id/decisions` | Agent decisions and reasoning |

## Getting Started

### Prerequisites

- .NET 8.0 SDK
- Node.js 18+ and npm
- SQL Server (LocalDB or full edition)

### Backend

```bash
# Restore dependencies and build
dotnet restore
dotnet build

# Apply database migrations (auto-applied in development mode)
dotnet ef database update --project SpecFlowAI.Infrastructure --startup-project SpecFlowAI.Api

# Start the API
dotnet run --project SpecFlowAI.Api
```

The API runs at `https://localhost:7001` by default.

### Frontend

```bash
cd specflow-ai-frontend

# Install dependencies
npm install

# Start the development server
npm run dev
```

The frontend runs at `http://localhost:5173`. API requests are automatically proxied to the backend.

### Configuration

Edit settings in `SpecFlowAI.Api/appsettings.json`:

```json
{
  "Llm": {
    "BaseUrl": "https://api.openai.com",
    "ApiKey": "YOUR_OPENAI_API_KEY",
    "Model": "gpt-4.1-mini"
  },
  "Jwt": {
    "SecretKey": "CHANGE_THIS_IN_PRODUCTION",
    "Issuer": "SpecFlowAI",
    "Audience": "SpecFlowAI-Clients",
    "ExpiryMinutes": "60"
  }
}
```

### Running Tests

```bash
dotnet test
```

## Project Structure

```
SpecFlow-AI-epam.net/
├── SpecFlowAI.Domain/            # Domain entities and enums
│   ├── Entities/                  # 11 entities (Project, Epic, Story, User, etc.)
│   └── Enums/                     # ProjectStatus, AgentType, UserRole
├── SpecFlowAI.Application/       # Business logic layer
│   ├── Agents/                    # 5 AI agents + IAgent interface
│   ├── Services/                  # Orchestrator, Auth, QA, Metrics services
│   ├── DTOs/                      # 12 DTO files + PagedResult
│   ├── Llm/                       # ILlmClient abstraction
│   └── Mappings/                  # Entity → DTO mapping extensions
├── SpecFlowAI.Infrastructure/    # Infrastructure implementations
│   ├── Class1.cs                  # DbContext (Fluent API configuration)
│   ├── Llm/                       # OpenAI HTTP client + Stub client
│   ├── Services/                  # AuthService, MetricsService
│   └── Migrations/                # EF Core migration files
├── SpecFlowAI.Api/               # REST API layer
│   ├── Controllers/               # 12 API controllers
│   ├── Validators/                # FluentValidation validators
│   ├── Middleware/                 # Global exception handler
│   └── Program.cs                 # DI, JWT, CORS, Hangfire, Serilog configuration
├── SpecFlowAI.Tests/             # xUnit unit tests
├── specflow-ai-frontend/         # React SPA
│   └── src/
│       ├── api/                   # Axios API modules (5 files)
│       ├── components/            # Navbar, Sidebar, Layout, ProtectedRoute
│       ├── context/               # AuthContext (JWT token management)
│       └── pages/                 # 9 page components
└── SpecFlowAI.sln                # Solution file
```

## License

MIT
