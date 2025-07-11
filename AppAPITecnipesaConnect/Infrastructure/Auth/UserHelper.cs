using System;
using System.Security.Claims;
using System.Web.Http;
using System.IdentityModel.Tokens.Jwt;

namespace AppAPITecnipesaConnect.Infrastructure.Auth
{
    /// <summary>
    /// Helper para obtener información del usuario actual desde el token JWT
    /// </summary>
    public static class UserHelper
    {
        /// <summary>
        /// Obtiene el ID del usuario actual desde el token JWT
        /// </summary>
        /// <param name="controller">Controlador de la API</param>
        /// <returns>ID del usuario o null si no se puede obtener</returns>
        public static string GetCurrentUserId(ApiController controller)
        {
            try
            {
                if (controller?.User?.Identity?.IsAuthenticated != true)
                    return null;

                var claimsPrincipal = controller.User as ClaimsPrincipal;
                if (claimsPrincipal == null)
                    return null;

                // Buscar el claim que contiene el ID del usuario
                var userIdClaim = claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier) ?? 
                                 claimsPrincipal.FindFirst(JwtRegisteredClaimNames.Sub) ??
                                 claimsPrincipal.FindFirst("sub");

                return userIdClaim?.Value;
            }
            catch (Exception)
            {
                // En caso de error, retornar null
                return null;
            }
        }

        /// <summary>
        /// Obtiene el nombre del usuario actual desde el token JWT
        /// </summary>
        /// <param name="controller">Controlador de la API</param>
        /// <returns>Nombre del usuario o null si no se puede obtener</returns>
        public static string GetCurrentUserName(ApiController controller)
        {
            try
            {
                if (controller?.User?.Identity?.IsAuthenticated != true)
                    return null;

                var claimsPrincipal = controller.User as ClaimsPrincipal;
                if (claimsPrincipal == null)
                    return null;

                // Buscar el claim que contiene el nombre del usuario
                var userNameClaim = claimsPrincipal.FindFirst(ClaimTypes.Name) ?? 
                                   claimsPrincipal.FindFirst(JwtRegisteredClaimNames.UniqueName) ??
                                   claimsPrincipal.FindFirst("unique_name");

                return userNameClaim?.Value;
            }
            catch (Exception)
            {
                // En caso de error, retornar null
                return null;
            }
        }

        /// <summary>
        /// Obtiene el rol del usuario actual desde el token JWT
        /// </summary>
        /// <param name="controller">Controlador de la API</param>
        /// <returns>Rol del usuario o null si no se puede obtener</returns>
        public static string GetCurrentUserRole(ApiController controller)
        {
            try
            {
                if (controller?.User?.Identity?.IsAuthenticated != true)
                    return null;

                var claimsPrincipal = controller.User as ClaimsPrincipal;
                if (claimsPrincipal == null)
                    return null;

                // Buscar el claim que contiene el rol del usuario
                var roleClaim = claimsPrincipal.FindFirst(ClaimTypes.Role) ?? 
                               claimsPrincipal.FindFirst("role");

                return roleClaim?.Value;
            }
            catch (Exception)
            {
                // En caso de error, retornar null
                return null;
            }
        }
    }
} 