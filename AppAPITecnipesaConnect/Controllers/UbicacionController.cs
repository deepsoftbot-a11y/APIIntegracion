using AppAPITecnipesaConnect.Applicacion.Ubicaciones;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using Serilog;
using System;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    [JwtAuthorizationFilter]
    [RoutePrefix("api/ubicacion")]
    public class UbicacionController : ApiController
    {
        private readonly GetZona _getZona;
        private readonly ILogger _logger = Log.ForContext<UbicacionController>();
        
        public UbicacionController(GetZona getZona)
        {
            _getZona = getZona;
        }

        /// <summary>
        /// Obtiene todas las zonas disponibles.
        /// </summary>
        /// <returns>Lista de zonas</returns>
        /// <response code="200">Lista de zonas obtenida exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("Listar")]
        public IHttpActionResult Get()
        {
            try
            {
                _logger.Information("Iniciando obtención de ubicaciones");
                
                var zonas = _getZona.AllZonas();
                
                _logger.Information("Se encontraron {Cantidad} ubicaciones", zonas?.Count ?? 0);
                return Ok(zonas);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener zonas");
                return BadRequest(ex.Message);
            }
        }
    }
}
