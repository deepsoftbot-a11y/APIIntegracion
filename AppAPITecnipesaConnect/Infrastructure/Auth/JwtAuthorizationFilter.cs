using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Linq;

namespace AppAPITecnipesaConnect.Infrastructure.Auth
{
    public class JwtAuthorizationFilter : AuthorizationFilterAttribute
    {
        public override void OnAuthorization(HttpActionContext actionContext)
        {
            // Verifica si el método o el controlador tiene [AllowAnonymous]
            bool allowAnonymous = actionContext.ActionDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any() ||
                                  actionContext.ControllerContext.ControllerDescriptor.GetCustomAttributes<AllowAnonymousAttribute>().Any();
            if (allowAnonymous)
            {
                // No validar autenticación
                return;
            }

            var jwtService = (IJwtService)GlobalConfiguration.Configuration.DependencyResolver.GetService(typeof(IJwtService));
            if (jwtService == null)
            {
                throw new InvalidOperationException("No se pudo resolver IJwtService desde el contenedor de dependencias.");
            }

            if (actionContext.Request.Headers.Authorization == null || 
                !actionContext.Request.Headers.Authorization.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase))
            {
                throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent("Token no proporcionado")
                });
            }

            var token = actionContext.Request.Headers.Authorization.Parameter;
            var principal = jwtService.ValidateToken(token);

            if (principal == null)
            {
                throw new HttpResponseException(new HttpResponseMessage(HttpStatusCode.Unauthorized)
                {
                    Content = new StringContent("Token inválido")
                });
            }

            actionContext.RequestContext.Principal = principal;
        }
    }
} 