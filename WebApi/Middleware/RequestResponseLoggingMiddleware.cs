using Serilog.Context;

namespace WebApi.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _requestDelegate;
        public RequestResponseLoggingMiddleware(RequestDelegate requestDelegate)
        {
            _requestDelegate = requestDelegate;
        }
        public Task Invoke(HttpContext context)
        {
            using(LogContext.PushProperty("CorrelationId" ,context.TraceIdentifier))
            {
                return _requestDelegate(context);
            }
        }
    }
}
