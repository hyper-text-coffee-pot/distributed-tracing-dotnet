# .NET API Backend Requirements for OpenTelemetry Demo

## Overview
Build a simple .NET API endpoint that demonstrates OpenTelemetry distributed tracing with automatic W3C Trace Context propagation from a browser frontend.

## Purpose
This is for a blog post demonstrating how OpenTelemetry works with .NET. The API should show how .NET automatically extracts trace context from incoming HTTP headers and maintains it across request-scoped activities.

## Required Endpoint

**Endpoint**: `GET /api/trace` (or any path you prefer)

**Request Headers** (automatically sent by frontend):
- `traceparent`: W3C Trace Context header (format: `00-{traceId}-{spanId}-{flags}`)
- Example: `00-0af7651916cd43dd8448eb211c80319c-b7ad6b7169203331-01`

## What the Backend Must Do

### 1. OpenTelemetry Configuration
- Configure OpenTelemetry to use W3C Trace Context propagation (should be default)
- Ensure the Activity/tracing infrastructure is properly set up
- .NET should automatically extract the `traceparent` header - no manual parsing needed

### 2. Create a Custom Activity
Inside the endpoint handler:
- Create a custom Activity with a descriptive name (e.g., "ProcessDemoRequest")
- Add tags/attributes to the activity (optional, for demonstration)
- The activity should automatically inherit the trace context from the incoming request

### 3. Capture Request-Scoped Information
Gather the following from the current Activity context:
- **TraceId**: From `Activity.Current.TraceId`
- **SpanId**: From `Activity.Current.SpanId`
- **ParentSpanId**: From `Activity.Current.ParentSpanId`
- **Activity Name**: From `Activity.Current.OperationName` or `DisplayName`

### 4. Generate/Capture Logs (Optional but Nice)
- Create some sample log entries within the request scope
- These logs should automatically include the TraceId when structured logging is configured
- Return these log messages in the response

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

**Fields**:
- `traceId` (string): The trace ID from Activity.Current - should match the incoming traceparent
- `spanId` (string): Current span ID
- `parentSpanId` (string): Parent span ID (the span ID from the incoming traceparent)
- `activityName` (string): Name of the custom activity
- `logs` (array): Array of log message strings
- `additionalData` (object, optional): Any other information you want to include

## CORS Configuration
Since the frontend runs on `http://localhost:8080`, you'll need to configure CORS:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:8080")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

## Key Learning Points to Demonstrate

1. **Automatic Trace Context Extraction**: .NET automatically reads the `traceparent` header
2. **Request-Scoped Context**: All activities within the request share the same TraceId
3. **No Manual Header Parsing**: You don't manually parse the traceparent header - .NET does it
4. **Activity Hierarchy**: Your custom activity becomes a child of the incoming span

## Example Code Structure (Pseudocode)

```csharp
[HttpGet("/api/trace")]
public IActionResult GetTraceInfo()
{
    // Create custom activity
    using var activity = MyActivitySource.StartActivity("ProcessDemoRequest");
    
    // Add some tags
    activity?.SetTag("demo.type", "blog-example");
    
    // Get current trace context (automatically from incoming traceparent)
    var currentActivity = Activity.Current;
    
    var response = new
    {
        TraceId = currentActivity?.TraceId.ToString(),
        SpanId = currentActivity?.SpanId.ToString(),
        ParentSpanId = currentActivity?.ParentSpanId.ToString(),
        ActivityName = currentActivity?.DisplayName,
        Logs = new[]
        {
            "Processing demo request",
            "Custom activity created",
            $"TraceId: {currentActivity?.TraceId}"
        }
    };
    
    return Ok(response);
}
```

## Expected Behavior

1. Frontend sends request with `traceparent: 00-ABC123...-DEF456...-01`
2. .NET automatically extracts trace context and sets `Activity.Current`
3. Your custom activity inherits the TraceId (ABC123...)
4. You return the activity information
5. Frontend verifies the TraceId matches what it sent
6. ✅ Distributed tracing confirmed!

## Testing

1. Run the API (default: http://localhost:5000)
2. Frontend should be at http://localhost:8080
3. Click button on frontend
4. Verify the TraceId in your response matches what the frontend sent
5. Check that all logs in the request scope share the same TraceId

## Minimal Packages Needed

- `System.Diagnostics.DiagnosticSource` (includes Activity API, usually already in ASP.NET Core)
- OpenTelemetry packages are optional for this demo - the Activity API is built into .NET

## Notes

- This is a demo/blog example, so keep it simple
- Focus on showing how trace context automatically propagates
- The key insight: developers don't manually handle the traceparent header
- .NET's Activity API does all the heavy lifting automatically
