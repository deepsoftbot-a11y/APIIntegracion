using System;
using System.Diagnostics;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using Serilog;

namespace AppAPITecnipesaConnect.App_Start
{
    public class LoggingActionFilter : ActionFilterAttribute
    {
        private static readonly ILogger Logger = Log.ForContext<LoggingActionFilter>();
        private Stopwatch _stopwatch;

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            _stopwatch = Stopwatch.StartNew();
            var request = actionContext.Request;
            Logger.Information(
                "Incoming {Method} request to {Url} from {IP}",
                request.Method,
                request.RequestUri,
                request.GetClientIpAddress());
        }

        public override void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
        {
            _stopwatch.Stop();
            var response = actionExecutedContext.Response;
            var statusCode = response?.StatusCode.ToString() ?? "Error";
            var exception = actionExecutedContext.Exception;

            if (exception != null)
            {
                Logger.Error(exception, "Error processing request: {Message}", exception.Message);
            }
            else
            {
                Logger.Information(
                    "Request completed in {ElapsedMilliseconds}ms with status {StatusCode}",
                    _stopwatch.ElapsedMilliseconds,
                    statusCode);
            }
        }
    }

    public static class HttpRequestMessageExtensions
    {
        public static string GetClientIpAddress(this System.Net.Http.HttpRequestMessage request)
        {
            // Verificar si la solicitud contiene el contexto HTTP
            if (request.Properties.ContainsKey("MS_HttpContext"))
            {
                var httpContext = request.Properties["MS_HttpContext"] as System.Web.HttpContextBase;
                if (httpContext != null)
                {
                    return httpContext.Request.UserHostAddress;
                }
            }

            // Intentar obtener la dirección IP desde OwinContext (si se usa OWIN)
            if (request.Properties.ContainsKey("MS_OwinContext"))
            {
                dynamic owinContext = request.Properties["MS_OwinContext"];
                if (owinContext != null)
                {
                    return owinContext.Request.RemoteIpAddress;
                }
            }

            // Si no se puede determinar la IP, devolver un valor predeterminado
            return "Unknown";
        }
    }
} 