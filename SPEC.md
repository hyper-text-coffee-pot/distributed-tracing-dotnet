# OpenTelemetry Distributed Tracing Demo - Complete Specification

## Overview
Simple demonstration of OpenTelemetry distributed tracing between a browser frontend and .NET backend API. This demo shows how W3C Trace Context automatically propagates from client to server using the `traceparent` header.

## Goal
Create a minimal containerized application with:
1. **Frontend**: Web page with a button that sends traced requests
2. **Backend**: .NET API that automatically extracts and continues the trace
3. **Demonstration**: Visual proof that TraceId propagates across service boundaries
4. **One-Command Setup**: `docker compose up --build`

## 🤖 How to Use This Spec with AI Coding Assistants

This specification file is designed to be used with AI assistants like GitHub Copilot, Copilot Chat, or other AI coding tools to rapidly scaffold your OpenTelemetry demo project.

### Recommended Approach

**1. Start a New Repository**
```bash
# Create and navigate to your new project folder
mkdir my-otel-demo
cd my-otel-demo
git init
```

**2. Add This Spec File**
- Copy `SPEC.md` to the root of your new repository
- This becomes your single source of truth

**3. Use AI Chat to Generate Code**

Open GitHub Copilot Chat (or your preferred AI assistant) and use this prompt:

```
I have a SPEC.md file in my workspace that contains complete specifications 
for an OpenTelemetry distributed tracing demo with a frontend and .NET backend.

Please read the SPEC.md file and help me implement this project by:

1. First, remind me to create the .NET backend project in Visual Studio 
   with Docker support enabled (as specified in the Prerequisites section)

2. After I confirm the backend project is created, generate the following files:
   - frontend/index.html (with all the trace generation JavaScript code)
   - frontend/Dockerfile (nginx configuration)
   - compose.yaml (root level, Docker Compose orchestration)
   - .gitignore (for .NET and frontend development)

3. Then, generate the backend code modifications:
   - Controllers/TraceController.cs (complete implementation)
   - Program.cs updates (CORS configuration and HTTPS disable)

4. Walk me through testing the implementation

Please start by reading SPEC.md and confirming you understand the requirements.
```

**4. Iterative Implementation**

The AI will guide you step-by-step. Key points:
- ✅ AI will remind you to create the backend in Visual Studio first (critical!)
- ✅ AI can generate all frontend code at once
- ✅ AI can generate the TraceController with proper Activity/tracing code
- ✅ AI can update Program.cs with CORS and configuration
- ✅ AI can create the compose.yaml with proper service definitions

**5. Alternative: File-by-File Approach**

If you prefer more control, ask the AI to generate one file at a time:

```
Based on SPEC.md, please generate the frontend/index.html file with:
- Manual traceparent header generation
- Button click handler
- Trace ID display and verification
- All the styling shown in the spec
```

Then move to the next file:
```
Based on SPEC.md, generate the backend/OpenTelemetry/Controllers/TraceController.cs 
file with the complete Activity creation and trace extraction logic.
```

### Tips for Best Results

**✅ Do:**
- Reference SPEC.md explicitly in your prompts
- Ask AI to verify it understood the spec before generating code
- Generate backend modifications AFTER creating the VS project
- Ask AI to explain what each piece of code does
- Request the AI include comments in generated code

**❌ Don't:**
- Ask AI to create the .NET project structure (use Visual Studio instead)
- Skip the Docker support checkbox in Visual Studio
- Try to generate everything at once without confirming understanding
- Forget to ask AI to update Program.cs for CORS

### Example Workflow

1. **You**: "Read SPEC.md and tell me the first step"
2. **AI**: "First, create the backend in Visual Studio with Docker support..."
3. **You**: "Done. Backend project created."
4. **AI**: "Great! Now I'll generate frontend/index.html..." *(generates code)*
5. **You**: "Generate the TraceController next"
6. **AI**: *(generates TraceController.cs with Activity code)*
7. **You**: "Update Program.cs for CORS"
8. **AI**: *(shows Program.cs updates)*
9. **You**: "Generate compose.yaml"
10. **AI**: *(generates Docker Compose configuration)*

### Why This Approach Works

- 📋 **Complete Spec**: AI has all requirements in one file
- 🎯 **Specific Examples**: Spec includes exact code samples for AI to reference
- 🔄 **Iterative**: Step-by-step prevents overwhelming output
- ✅ **Validation**: AI can verify generated code against spec requirements
- 🧪 **Testable**: Spec includes success criteria for validation

### What the AI Can Generate

Based on this spec, AI assistants can create:
- ✅ Complete `frontend/index.html` (300+ lines with styles and JavaScript)
- ✅ Frontend Dockerfile (nginx configuration)
- ✅ Backend `TraceController.cs` (with ActivitySource, tags, logging)
- ✅ Backend response model classes
- ✅ Program.cs modifications (CORS, HTTPS config)
- ✅ `compose.yaml` (multi-service orchestration)
- ✅ `.gitignore` (frontend + .NET patterns)
- ✅ README.md with usage instructions

### What You Must Do Manually

- ⚠️ Create the initial .NET project in Visual Studio with Docker support
- ⚠️ Test the implementation
- ⚠️ Adjust ports if there are conflicts
- ⚠️ Update API URLs if you change the backend port

## Project Structure

```
project-root/
├── frontend/
│   ├── index.html              # Main HTML page with trace generation
│   └── Dockerfile              # nginx container configuration
├── backend/
│   └── OpenTelemetry/          # .NET Web API project
│       ├── Controllers/
│       │   └── TraceController.cs
│       ├── Program.cs
│       ├── OpenTelemetry.csproj
│       └── Dockerfile
├── compose.yaml                # Docker Compose orchestration
├── SPEC.md                     # This complete specification file
├── .gitignore
└── README.md
```

## Prerequisites

Before starting, ensure you have:
- **Docker Desktop** installed and running
- **Visual Studio 2022+** (recommended for backend creation)
- **.NET 10.0 SDK** (or latest .NET version)
- **Basic understanding** of Docker and ASP.NET Core

## Quick Start Guide

### Step 1: Create Backend Project (IMPORTANT - Do This First!)

**Use Visual Studio to create the backend project:**

1. Open Visual Studio → Create New Project → **ASP.NET Core Web API**
2. Name: `OpenTelemetry`, Location: `your-repo/backend`
3. **⚠️ Critical**: Enable **"Enable Docker"** checkbox during project creation
   - This auto-generates the Dockerfile with all necessary plumbing
   - Saves hours of manual Docker configuration
   - Includes multi-stage build, security settings, and VS debugging support

> **Why Visual Studio?** The generated Dockerfile and project structure includes significant plumbing that's tedious to write manually. Visual Studio's containerization option creates a production-ready setup automatically.

### Step 2: Add Frontend Files

Create the `frontend/` folder with:
- `index.html` (see Frontend Requirements section below)
- `Dockerfile` (nginx configuration)

### Step 3: Add Root Configuration

- Create `compose.yaml` at project root (see Docker Setup Details section)
- Create `.gitignore` as needed

### Step 4: Run Everything

```bash
docker compose up --build
```

Access at http://localhost:8080

## Architecture

```
Docker Compose Environment (otel-network)
┌─────────────────────────────────────────────────────┐
│                                                     │
│  Frontend Container        Backend Container       │
│  ┌──────────────────┐      ┌──────────────┐       │
│  │  nginx:80        │      │ .NET API     │       │
│  │  localhost:8080  │      │ localhost:5000│       │
│  │                  │      │              │       │
│  │  [Button]        │─────→│ [Controller] │       │
│  │                  │fetch │              │       │
│  │                  │      │ [Activity]   │       │
│  │                  │      │ [Logs]       │       │
│  │                  │←─────│              │       │
│  │  [Display Logs]  │      │              │       │
│  └──────────────────┘      └──────────────┘       │
│                                                     │
└─────────────────────────────────────────────────────┘
              docker compose up --build
```

## Local Development Setup

### Docker Configuration
- **Frontend Dockerfile**: nginx container to serve static HTML
- **Backend Dockerfile**: .NET multi-stage build for API
- **compose.yaml** (root): Orchestrates both frontend and backend containers
- **Shared network**: Both containers communicate via Docker bridge network
- Easy spin-up with `docker compose up --build` from project root

## Frontend Requirements

### 1. HTML Structure
- Simple page with a button
- Display area for returned logs
- Minimal styling

### 2. OpenTelemetry Setup (Implementation Choice)
**Implementation Used**: Manual `traceparent` header generation (Option B)

This demo uses manual header generation to clearly demonstrate the W3C Trace Context format:
- Generates 128-bit Trace ID using `crypto.getRandomValues()`
- Generates 64-bit Span ID
- Constructs `traceparent` header: `00-{traceId}-{spanId}-01`
- Sends header with fetch request

**Alternative (Not Used)**: Full OTel SDK with automatic instrumentation
```javascript
// For production use, consider:
// @opentelemetry/api
// @opentelemetry/sdk-trace-web
// @opentelemetry/instrumentation-fetch
```

The manual approach is clearer for educational purposes and requires no additional dependencies.

### 3. Button Click Handler
- Add event listener to button
- Make fetch request to .NET API endpoint
- Include trace context (automatic with OTel or manual)
- Handle response
- Display logs on page

### 4. Display Response
- Parse JSON response from backend
- Show activity information (TraceId, SpanId, etc.)
- Display captured logs
- Format for readability

## Backend Requirements (.NET)

### Overview
Build a simple .NET API endpoint that demonstrates OpenTelemetry distributed tracing with automatic W3C Trace Context propagation from the browser frontend.

### Purpose
Demonstrate how .NET automatically extracts trace context from incoming HTTP headers and maintains it across request-scoped activities without manual intervention.

### Required Endpoint

**Endpoint**: `GET /api/trace`

**Request Headers** (automatically sent by frontend):
- `traceparent`: W3C Trace Context header (format: `00-{traceId}-{spanId}-{flags}`)
- Example: `00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01`

### 1. OpenTelemetry/Activity Configuration
**Requirements**:
- Use W3C Trace Context propagation (should be default in ASP.NET Core)
- .NET automatically extracts the `traceparent` header - no manual parsing needed
- Activity/tracing infrastructure is built into .NET (no additional packages required)

**Implementation**:
- ActivitySource created: `new ActivitySource("OpenTelemetry.Demo", "1.0.0")`
- Activity API is in `System.Diagnostics` namespace (already included)

### 2. Create Custom Activity
**Requirements**:
- Create a custom Activity with descriptive name (e.g., "ProcessDemoRequest")
- Add tags/attributes to the activity for demonstration
- Activity automatically inherits trace context from incoming request

**Implementation Example**:
```csharp
// Create ActivitySource (static field in controller)
private static readonly ActivitySource ActivitySource = new("OpenTelemetry.Demo", "1.0.0");

// In endpoint method
using var activity = ActivitySource.StartActivity("ProcessDemoRequest");
activity?.SetTag("demo.type", "blog-example");
activity?.SetTag("demo.purpose", "opentelemetry-demonstration");
```

### 3. Capture Request-Scoped Information
**Requirements**:
Gather the following from `Activity.Current`:
- **TraceId**: From `Activity.Current.TraceId` (should match incoming traceparent)
- **SpanId**: From `Activity.Current.SpanId` (current span)
- **ParentSpanId**: From `Activity.Current.ParentSpanId` (span from traceparent)
- **Activity Name**: From `Activity.Current.DisplayName` or `OperationName`

**Implementation Example**:
```csharp
var currentActivity = Activity.Current;
var traceId = currentActivity?.TraceId.ToString();
var spanId = currentActivity?.SpanId.ToString();
var parentSpanId = currentActivity?.ParentSpanId.ToString();
```

### 4. Generate/Capture Logs
**Requirements**:
- Create sample log entries within request scope
- Use structured logging (ILogger)
- Logs automatically include TraceId when structured logging is configured
- Return log messages in response

**Implementation Example**:
```csharp
_logger.LogInformation("Processing demo request with TraceId: {TraceId}", currentActivity?.TraceId);
_logger.LogInformation("Custom activity '{ActivityName}' created", currentActivity?.DisplayName);
```

### 5. Return JSON Response

**Required Response Format**:
```json
{
  "traceId": "0af7651916cd43dd8448eb211c80319c",
  "spanId": "b7ad6b7169203331",
  "parentSpanId": "789abc...",
  "activityName": "ProcessDemoRequest",
  "logs": [
    "Processing demo request",
    "Custom activity created",
    "Additional log message"
  ],
  "additionalData": {
    "timestamp": "2026-02-20T10:30:00Z",
    "customField": "any other data you want"
  }
}
```

**Response Model**:
```csharp
public class TraceInfoResponse
{
    public string TraceId { get; set; } = string.Empty;
    public string SpanId { get; set; } = string.Empty;
    public string ParentSpanId { get; set; } = string.Empty;
    public string ActivityName { get; set; } = string.Empty;
    public List<string> Logs { get; set; } = new();
    public Dictionary<string, object>? AdditionalData { get; set; }
}
```

### 6. CORS Configuration
**Requirements**:
Since frontend runs on `http://localhost:8080`, configure CORS:

**Implementation** (in `Program.cs`):
```csharp
// Add to services
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:8080")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add to middleware pipeline
app.UseCors();
```

### 7. HTTP vs HTTPS Configuration
**Requirements**:
For local container development, disable HTTPS:

**Implementation** (in `Program.cs`):
```csharp
// Comment out HTTPS redirection
// app.UseHttpsRedirection();
```

**Environment Variables** (in `compose.yaml`):
```yaml
environment:
  - ASPNETCORE_ENVIRONMENT=Development
  - ASPNETCORE_HTTP_PORTS=8080
  # No HTTPS port needed for local development
```

### Complete Controller Example

```csharp
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace OpenTelemetry.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TraceController : ControllerBase
    {
        private static readonly ActivitySource ActivitySource = new("OpenTelemetry.Demo", "1.0.0");
        private readonly ILogger<TraceController> _logger;

        public TraceController(ILogger<TraceController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetTraceInfo()
        {
            // Create custom activity (inherits trace context automatically)
            using var activity = ActivitySource.StartActivity("ProcessDemoRequest");
            
            // Add custom tags
            activity?.SetTag("demo.type", "blog-example");
            activity?.SetTag("demo.purpose", "opentelemetry-demonstration");
            activity?.SetTag("demo.timestamp", DateTime.UtcNow.ToString("o"));
            
            // Get current activity context
            var currentActivity = Activity.Current;
            
            // Create log messages
            var logs = new List<string>
            {
                "Processing demo request",
                "Custom activity created successfully",
                $"TraceId: {currentActivity?.TraceId}",
                $"SpanId: {currentActivity?.SpanId}",
                $"Current time: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC"
            };
            
            // Structured logging (TraceId automatically included)
            _logger.LogInformation("Processing demo request with TraceId: {TraceId}", 
                currentActivity?.TraceId);
            
            // Build response
            var response = new TraceInfoResponse
            {
                TraceId = currentActivity?.TraceId.ToString() ?? "N/A",
                SpanId = currentActivity?.SpanId.ToString() ?? "N/A",
                ParentSpanId = currentActivity?.ParentSpanId.ToString() ?? "N/A",
                ActivityName = currentActivity?.DisplayName ?? "N/A",
                Logs = logs,
                AdditionalData = new Dictionary<string, object>
                {
                    { "timestamp", DateTime.UtcNow },
                    { "activityDuration", activity?.Duration.TotalMilliseconds ?? 0 },
                    { "tags", activity?.Tags.ToDictionary(t => t.Key, t => t.Value) ?? new() }
                }
            };
            
            return Ok(response);
        }
    }
}
```

### Expected Behavior

1. Frontend sends request with `traceparent: 00-ABC123...-DEF456...-01`
2. ASP.NET Core automatically extracts trace context and sets `Activity.Current`
3. Your custom activity inherits the TraceId (ABC123...)
4. All operations in the request share the same TraceId
5. Response returns activity information
6. Frontend verifies the TraceId matches what it sent
7. ✅ Distributed tracing confirmed!

### Testing the Backend

1. **Unit Testing**:
   - Verify ActivitySource is created correctly
   - Test activity creation and tagging
   - Validate response model structure

2. **Integration Testing**:
   - Send request with `traceparent` header
   - Verify TraceId in response matches sent TraceId
   - Confirm ParentSpanId matches SpanId from request
   - Check all logs share the same TraceId

3. **Manual Testing**:
   - Run API: `docker compose up backend` or from Visual Studio
   - Use frontend at http://localhost:8080 to send requests
   - Check browser DevTools Network tab for `traceparent` header
   - Verify response shows matching TraceId

### Minimal Packages Needed

- `System.Diagnostics.DiagnosticSource` (includes Activity API, already in ASP.NET Core)
- No additional OpenTelemetry packages required - Activity API is built into .NET
- Standard ASP.NET Core packages for Web API

### Implementation Status

✅ **Fully Implemented** in `backend/OpenTelemetry/Controllers/TraceController.cs`
- ActivitySource: "OpenTelemetry.Demo"
- Custom activity: "ProcessDemoRequest"
- Tags: demo.type, demo.purpose, demo.timestamp
- CORS configured for localhost:8080
- HTTPS disabled for local container development

## Implementation Checklist

### Setup Phase
- [x] **Create backend Web API project using Visual Studio with Docker support enabled**
- [x] Create frontend folder structure
- [x] Create frontend Dockerfile for serving static HTML
- [x] Verify backend Dockerfile was auto-generated by Visual Studio
- [x] Create root compose.yaml to orchestrate both containers

### Frontend Implementation
- [x] Create basic HTML page structure
- [x] Add button and output display area
- [x] Implement manual `traceparent` header generation
- [x] Implement button click handler
- [x] Make fetch request to backend
- [x] Display response data on page
- [x] Add styling for readability

### Backend Implementation
- [x] Create TraceController in backend
- [x] Implement Activity creation and trace extraction
- [x] Configure CORS for container communication
- [x] Disable HTTPS redirection for local containers
- [x] Add structured logging with TraceId

### Testing & Validation
- [x] Verify `traceparent` header is sent
- [x] Confirm backend receives and uses trace context
- [x] Test end-to-end trace propagation
- [x] Verify TraceId matches between frontend and backend
- [x] Test with `docker compose up --build`

## What This Demonstrates

1. **W3C Trace Context Propagation**: How `traceparent` header connects frontend and backend
2. **Distributed Tracing**: Single trace spanning multiple services
3. **.NET Activity API**: How .NET automatically handles trace context
4. **Request-Scoped Context**: All logs within the request share the same TraceId
5. **Zero Manual Wiring**: Context propagation happens automatically
6. **Containerized Microservices**: Complete multi-container setup with Docker Compose
7. **Service Communication**: Frontend and backend containers communicate via shared network

## Success Criteria

✅ **All criteria met!**

- ✅ Button click triggers API request
- ✅ `traceparent` header is sent with request
- ✅ .NET backend extracts trace context automatically
- ✅ Custom activity is created within trace
- ✅ Logs include TraceId from incoming request
- ✅ Response data displays on page with trace verification
- ✅ Demonstrates distributed tracing concept
- ✅ Both services run in Docker containers
- ✅ One-command setup with `docker compose up`

## Key Learning Points for Blog

1. **W3C Trace Context Format**: Manual generation shows the exact header structure (`00-{traceId}-{spanId}-{flags}`)
2. **Automatic Extraction in .NET**: Backend automatically reads `traceparent` - no manual parsing needed
3. **Activity.Current Magic**: .NET's Activity API provides instant access to trace context
4. **Request Scope**: All activities/logs within a request automatically share the same TraceId
5. **Distributed Tracing**: Single trace ID flows seamlessly from browser → API
6. **Container Communication**: Demonstrates microservices architecture with Docker networking
7. **Zero Configuration**: Once set up, trace propagation happens automatically
8. **Parent-Child Relationships**: Backend span becomes child of frontend span

## Optional Enhancements

- Add input field to send custom data
- Display trace visualization
- Show multiple sequential API calls with same trace
- Demonstrate nested activities/spans
- Add error handling example

## Docker Setup Details

### Frontend Dockerfile
```dockerfile
# Simple nginx server to serve static HTML
FROM nginx:alpine
COPY index.html /usr/share/nginx/html/
EXPOSE 80
```

### Backend Dockerfile
```dockerfile
# Multi-stage .NET build
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
# ... (see backend/OpenTelemetry/Dockerfile for full details)
```

### compose.yaml (Root)
```yaml
services:
  frontend:
    build:
      context: ./frontend
      dockerfile: Dockerfile
    ports:
      - "8080:80"
    depends_on:
      - backend
    networks:
      - otel-network

  backend:
    build:
      context: ./backend/OpenTelemetry
      dockerfile: Dockerfile
    ports:
      - "5000:8080"
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
    networks:
      - otel-network

networks:
  otel-network:
    driver: bridge
```

### Usage
```bash
# From project root - Start both containers
docker compose up --build

# Access frontend at http://localhost:8080
# Backend API at http://localhost:5000

# Stop all containers
docker compose down
```

### Alternative: Debug Backend in Visual Studio
If you need to debug the backend:
```bash
# Start only frontend
docker compose up frontend

# Run backend from Visual Studio (F5)
# Update API_URL in index.html to match VS port (e.g., 5078)
```

## Complete .NET Backend Setup

### IMPORTANT: Create Project Using Visual Studio (Recommended)

**For the best experience, create the backend project using Visual Studio instead of the CLI:**

1. Open Visual Studio
2. Create New Project → **ASP.NET Core Web API**
3. Configure your project:
   - **Project Name**: `OpenTelemetry`
   - **Location**: `your-repo-path/backend`
   - **Framework**: `.NET 10.0` (or latest)
4. **⚠️ CRITICAL**: In Additional Information, check **"Enable Docker"** or **"Enable container support"**
   - This automatically generates a production-ready multi-stage Dockerfile
   - Saves significant manual configuration
   - Includes all necessary Docker plumbing and optimizations
5. Click Create

**Why Visual Studio?**
- Automatically generates optimized Dockerfile
- Sets up project structure with all necessary plumbing
- Configures container support properly
- Includes launchSettings.json with correct profiles
- Adds Docker-specific project properties

The generated Dockerfile is much more complete than what you'd write manually and includes:
- Multi-stage build optimization
- Proper user permissions
- Security best practices
- Visual Studio debugging support

### Alternative: Create via CLI (Less Recommended)

If you must use the command line:

```bash
# Create ASP.NET Core Web API project
dotnet new webapi -n OpenTelemetry -f net10.0

# Navigate to project directory
cd OpenTelemetry

# Add to solution (optional)
dotnet new sln -n OpenTelemetry
dotnet sln add OpenTelemetry.csproj
```

### Project File (OpenTelemetry.csproj)

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <DockerDefaultTargetOS>Linux</DockerDefaultTargetOS>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.1" />
  </ItemGroup>
</Project>
```

**Note**: No additional OpenTelemetry packages needed - Activity API is built into .NET!

### Program.cs Configuration

```csharp
namespace OpenTelemetry
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services
            builder.Services.AddControllers();
            
            // Configure CORS for frontend container
            builder.Services.AddCors(options =>
            {
                options.AddDefaultPolicy(policy =>
                {
                    policy.WithOrigins("http://localhost:8080")
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure HTTP request pipeline
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            // Enable CORS
            app.UseCors();

            // Skip HTTPS redirection for local container development
            // app.UseHttpsRedirection();

            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }
    }
}
```

### Backend Dockerfile (Multi-Stage Build)

> **💡 Important**: This Dockerfile is automatically generated when you create the project in Visual Studio with "Enable Docker" checked. You typically won't need to write this manually.
>
> If you see this Dockerfile in your `/backend/OpenTelemetry` folder after project creation, you're good to go!

```dockerfile
# Base runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# Build image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OpenTelemetry.csproj", "."]
RUN dotnet restore "./OpenTelemetry.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "./OpenTelemetry.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./OpenTelemetry.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OpenTelemetry.dll"]
```

## Key Concepts Explained

### W3C Trace Context Format

The `traceparent` header follows this format:
```
version-traceId-spanId-flags
00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01
```

- **version**: `00` (current version)
- **traceId**: 128-bit identifier (32 hex characters)
- **spanId**: 64-bit identifier (16 hex characters)
- **flags**: 8-bit field (01 = sampled)

### How Automatic Propagation Works

1. **Frontend**: Generates trace context and creates `traceparent` header
2. **HTTP Request**: Header sent with fetch() request
3. **ASP.NET Core**: Middleware automatically extracts trace context
4. **Activity.Current**: Populated with trace context from header
5. **Custom Activity**: Inherits TraceId and becomes child span
6. **Response**: Returns activity details back to frontend
7. **Verification**: Frontend confirms TraceId matches

### Activity Hierarchy

```
Frontend Span (generated in browser)
    TraceId: ABC123...
    SpanId: DEF456...
         ↓
    (HTTP request with traceparent header)
         ↓
Backend Span (in .NET)
    TraceId: ABC123...  ← Same trace!
    SpanId: GHI789...    (new span)
    ParentSpanId: DEF456... ← References frontend span
```

## Troubleshooting

### Common Issues

**1. Missing or Incomplete Dockerfile**
- **Symptom**: Backend Dockerfile is missing or doesn't have multi-stage build
- **Solution**: Recreate backend project in Visual Studio with "Enable Docker" option checked
- **Why**: Visual Studio auto-generates a complete, production-ready Dockerfile
- **Manual Alternative**: Copy the complete Dockerfile from the Backend Dockerfile section above

**2. Backend Project Structure Issues**
- **Symptom**: Missing files, incorrect folder structure, or Docker build errors
- **Solution**: Use Visual Studio to create the initial project (see "Complete .NET Backend Setup" section)
- **Note**: CLI project creation (`dotnet new webapi`) won't generate Docker support automatically

**3. CORS Errors**
- Verify frontend origin matches CORS configuration
- Check browser console for specific CORS error
- Ensure `app.UseCors()` is called before controllers

**4. Trace ID Mismatch**
- Verify `traceparent` header is being sent (check Network tab)
- Ensure .NET version supports Activity API (6.0+)
- Check that Activity.Current is not null

**5. SSL/HTTPS Errors in Container**
- Comment out `app.UseHttpsRedirection()` in Program.cs
- Remove `ASPNETCORE_HTTPS_PORTS` from compose.yaml
- Use HTTP-only endpoints for local development

**6. Container Build Failures**
- Verify Docker is running
- Check Dockerfile paths match project structure
- Ensure .csproj file is valid XML
- Confirm project was created in `/backend` folder

**7. Port Conflicts**
- Change ports in compose.yaml if 5000 or 8080 are in use
- Update API_URL in frontend/index.html to match
- Update CORS configuration if frontend port changes

## References

- [W3C Trace Context Specification](https://www.w3.org/TR/trace-context/)
- [.NET Activity API Documentation](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.activity)
- [OpenTelemetry Documentation](https://opentelemetry.io/)
- [ASP.NET Core CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
