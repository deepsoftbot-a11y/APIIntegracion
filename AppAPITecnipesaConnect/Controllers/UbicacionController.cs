using AppAPITecnipesaConnect.Applicacion.Ubicaciones;
using System;
using System.Web.Http;
using Serilog;

namespace AppAPITecnipesaConnect.Controllers
{
    public class UbicacionController : ApiController
    {
        private readonly GetZona _getZona;
        private readonly ILogger _logger = Log.ForContext<UbicacionController>();
        
        public UbicacionController(GetZona getZona)
        {
            _getZona = getZona;
        }
        
        public IHttpActionResult Get()
        {
            try
            {
                _logger.Information("Iniciando obtención de todas las zonas");
                
                var zonas = _getZona.AllZonas();
                
                _logger.Information("Se encontraron {Cantidad} zonas", zonas?.Count ?? 0);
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
