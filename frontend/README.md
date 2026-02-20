# OpenTelemetry Frontend Demo

A simple demonstration of OpenTelemetry distributed tracing between a browser frontend and .NET backend API.

## Files

- **index.html** - Frontend web page with button to trigger traced API calls
- **Dockerfile** - nginx container to serve the frontend
- **compose.yaml** - Docker Compose configuration for the frontend
- **SPEC.md** - Full specification and implementation details

## Quick Start

### 1. Start the Frontend Container

```bash
docker compose up
```

The frontend will be available at: http://localhost:8080

### 2. Start the .NET Backend

Run your .NET API from Visual Studio (F5) or command line. The backend should be running on `http://localhost:5000` (or update the API_URL in index.html).

### 3. Test the Integration

1. Open http://localhost:8080 in your browser
2. Click the "Call .NET API with Trace Context" button
3. The page will send a request with a `traceparent` header
4. Your .NET backend should extract the trace context and return activity logs
5. The frontend displays the trace information and logs

## How It Works

1. **Frontend generates trace context**: When you click the button, JavaScript generates a W3C-compliant `traceparent` header with:
   - Trace ID (128-bit)
   - Span ID (64-bit)
   - Trace flags

2. **Trace context propagates**: The `traceparent` header is sent with the fetch request

3. **Backend extracts context**: Your .NET backend (with OpenTelemetry configured) automatically extracts the trace context from the header

4. **Distributed tracing**: Both frontend and backend operations are part of the same trace, enabling end-to-end observability

## Backend Requirements

Your .NET API should:

1. Have OpenTelemetry configured to extract W3C trace context
2. Have an endpoint (e.g., `/api/trace`) that returns activity information
3. Return JSON with the following structure:

```json
{
  "traceId": "abc123...",
  "spanId": "def456...",
  "parentSpanId": "789ghi...",
  "activityName": "MyCustomActivity",
  "logs": [
    "Log message 1",
    "Log message 2"
  ]
}
```

## Configuration

Update the `API_URL` constant in [index.html](index.html) (around line 145) to match your backend URL:

```javascript
const API_URL = 'http://localhost:5000/api/trace'; // Update as needed
```

## Stopping the Container

```bash
docker compose down
```

## Troubleshooting

**CORS Errors**: Make sure your .NET backend allows CORS from `http://localhost:8080`

**Connection Refused**: Verify your .NET backend is running and accessible at the configured URL

**Trace ID Mismatch**: Ensure your .NET backend has OpenTelemetry configured to extract W3C Trace Context

## Learn More

See [SPEC.md](SPEC.md) for the complete specification and implementation details.
