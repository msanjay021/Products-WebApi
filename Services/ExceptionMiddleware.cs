using MyAwesomeApi.Models;

namespace MyAwesomeApi.Services
{
	public class ExceptionMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly ILogger<ExceptionMiddleware> _logger;

		public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
		{
			_next = next;
			_logger = logger;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			try
			{
				await _next(context); // Pass the request to the next piece of middleware
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "An unhandled exception occurred.");
				await HandleExceptionAsync(context, ex);
			}
		}

		private static Task HandleExceptionAsync(HttpContext context, Exception exception)
		{
			context.Response.ContentType = "application/json";
			context.Response.StatusCode = 500;

			var response = new ErrorResponse
			{
				StatusCode = context.Response.StatusCode,
				Message = "Internal Server Error. Please try again later."
			};

			return context.Response.WriteAsJsonAsync(response);
		}
	}
}
