using System.Diagnostics.CodeAnalysis;
using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Arc.Dst.CloudTims.Api.Handlers
{
    /// <summary>
    /// Constructor that accepts the injected components.
    /// </summary>
    /// <param name="logger">Component for recording errors.</param>
    [ExcludeFromCodeCoverage]
    public class DefaultExceptionHandler(ILogger<DefaultExceptionHandler> logger) : IExceptionHandler
    {
        #region Private Member Variables

        private ILogger<DefaultExceptionHandler> _logger = logger;

        #endregion

        #region Public Methods

        /// <summary>
        /// Trys to handle the exception by logging it and returning the message of the exception.
        /// </summary>
        /// <param name="httpContext">Content to send the response with.</param>
        /// <param name="exception">Details of the unhandled error.</param>
        /// <param name="cancellationToken">Token used to cancel this.  Not used.</param>
        /// <returns>Status fo handling the exception or not.</returns>
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            _logger.LogError(exception, "An unexpected error occurred");

            await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Type = exception.GetType().Name,
                Title = "An unexpected error occurred",
                Detail = exception.Message,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            });

            return true;
        }

        #endregion
    }
}
