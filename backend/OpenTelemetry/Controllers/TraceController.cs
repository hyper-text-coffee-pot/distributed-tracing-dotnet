using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace OpenTelemetry.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TraceController : ControllerBase
    {
        // ActivitySource for creating custom activities
        private static readonly ActivitySource ActivitySource = new("OpenTelemetry.Demo", "1.0.0");

        private readonly ILogger<TraceController> _logger;

        public TraceController(ILogger<TraceController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Demonstrates OpenTelemetry distributed tracing with automatic W3C Trace Context propagation
        /// </summary>
        [HttpGet]
        public IActionResult GetTraceInfo()
        {
            // Create a custom activity that will inherit the trace context from the incoming traceparent header
            using var activity = ActivitySource.StartActivity("ProcessDemoRequest");

            // Add some custom tags/attributes to the activity
            activity?.SetTag("demo.type", "blog-example");
            activity?.SetTag("demo.purpose", "opentelemetry-demonstration");
            activity?.SetTag("demo.timestamp", DateTime.UtcNow.ToString("o"));

            // Get the current activity (which has the trace context from the incoming request)
            var currentActivity = Activity.Current;

            // Create a list of log messages to return
            var logs = new List<string>
            {
                "Processing demo request",
                "Custom activity created successfully",
                $"TraceId: {currentActivity?.TraceId}",
                $"SpanId: {currentActivity?.SpanId}",
                $"Current time: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC"
            };

            // Log these messages using structured logging (in production, these would go to your logging provider)
            _logger.LogInformation("Processing demo request with TraceId: {TraceId}", currentActivity?.TraceId);
            _logger.LogInformation("Custom activity '{ActivityName}' created", currentActivity?.DisplayName);

            // Additional demonstration: simulate some work
            Thread.Sleep(10); // Simulate processing time
            logs.Add("Simulated processing completed");

            // Build the response object
            var response = new TraceInfoResponse
            {
                TraceId = currentActivity?.TraceId.ToString() ?? "N/A",
                SpanId = currentActivity?.SpanId.ToString() ?? "N/A",
                ParentSpanId = currentActivity?.ParentSpanId.ToString() ?? "N/A",
                ActivityName = currentActivity?.DisplayName ?? currentActivity?.OperationName ?? "N/A",
                Logs = logs,
                AdditionalData = new Dictionary<string, object>
                {
                    { "timestamp", DateTime.UtcNow },
                    { "serverTime", DateTime.Now },
                    { "activityDuration", activity?.Duration.TotalMilliseconds ?? 0 },
                    { "customMessage", "This demonstrates distributed tracing!" },
                    { "tags", activity?.Tags.ToDictionary(t => t.Key, t => t.Value) ?? new Dictionary<string, string?>() }
                }
            };

            _logger.LogInformation("Returning trace information. TraceId matched: {Matched}", 
                currentActivity?.TraceId != null);

            return Ok(response);
        }
    }

    /// <summary>
    /// Response model for trace information
    /// </summary>
    public class TraceInfoResponse
    {
        public string TraceId { get; set; } = string.Empty;
        public string SpanId { get; set; } = string.Empty;
        public string ParentSpanId { get; set; } = string.Empty;
        public string ActivityName { get; set; } = string.Empty;
        public List<string> Logs { get; set; } = new();
        public Dictionary<string, object>? AdditionalData { get; set; }
    }
}
