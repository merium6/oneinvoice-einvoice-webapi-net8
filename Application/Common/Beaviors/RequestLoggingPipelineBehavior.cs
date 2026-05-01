using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Shared;
using MediatR;
using Microsoft.Extensions.Logging;
using Serilog.Context;

namespace AutobizLogistics.Application.Common.Behaviors;

internal sealed class RequestLoggingPipelineBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : class where TResponse : Result
{
    private readonly ILogger<RequestLoggingPipelineBehavior<TRequest, TResponse>> _logger;

    public RequestLoggingPipelineBehavior(ILogger<RequestLoggingPipelineBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async  Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
       string requestName =typeof(TRequest).Name;

        _logger.LogInformation("Processing request {Requestname}", requestName);
        TResponse result = await next();

        if (result.IsSuccess)
        {
            _logger.LogInformation("Completed request {requestName}", requestName);
        }
        else {
            using (LogContext.PushProperty("Error", result.Error, true))
            {
                _logger.LogError("completed request {RequestName} with error", requestName);
            }
        }
        return result;
    }
}
