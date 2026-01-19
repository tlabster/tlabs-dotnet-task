using System.Net;
using System.Text.Json;

namespace TestApp.Server.Middleware
{
  public class ErrorHandlingMiddleware
  {
    private readonly RequestDelegate next;

    public ErrorHandlingMiddleware(RequestDelegate next)
    {
      this.next = next;
    }

    public async Task Invoke(HttpContext context)
    {
      try
      {
        await next(context);
      }
      catch (Exception ex)
      {
        await HandleExceptionAsync(context, ex);
      }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
      var status = ex switch
      {
        KeyNotFoundException => (int)HttpStatusCode.NotFound,
        ArgumentException => (int)HttpStatusCode.BadRequest,
        NotImplementedException => (int)HttpStatusCode.NotImplemented,
        _ => (int)HttpStatusCode.InternalServerError
      };

      var title = status switch
      {
        (int)HttpStatusCode.NotFound => "Not Found",
        (int)HttpStatusCode.BadRequest => "Bad Request",
        (int)HttpStatusCode.NotImplemented => "Not Implemented",
        _ => "Internal Server Error"
      };

      var problem = new
      {
        type = "about:blank",
        title,
        status,
        detail = ex.Message,
        traceId = context.TraceIdentifier
      };

      var payload = JsonSerializer.Serialize(problem);
      context.Response.ContentType = "application/problem+json";
      context.Response.StatusCode = status;
      return context.Response.WriteAsync(payload);
    }
  }
}