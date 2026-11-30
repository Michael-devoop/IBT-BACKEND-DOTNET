using System.Diagnostics;

namespace AddisEats.Api.Middleware;

public class RequestTimingMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<RequestTimingMiddleware> _logger;

	public RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task InvokeAsync(HttpContext context)
	{
		_logger.LogDebug("Handling {HttpMethod} {Path}", context.Request.Method, context.Request.Path);
		var stopwatch = Stopwatch.StartNew();
		await _next(context);
		stopwatch.Stop();
		var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

		var logLevel = elapsedMilliseconds > 1000
			? LogLevel.Warning
            : LogLevel.Information;

		_logger.Log(
			logLevel,
			"{HttpMethod} {Path} returned {StatusCode} in {ElapsedMilliseconds} ms",
			context.Request.Method,
			context.Request.Path,
			context.Response.StatusCode,
			elapsedMilliseconds
			);
	}

}