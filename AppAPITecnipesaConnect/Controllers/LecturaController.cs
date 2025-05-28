using AppAPITecnipesaConnect.Applicacion.UseCase;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    /// <summary>
    /// Controlador para la gestión de lecturas RFID
    /// </summary>
    /// 
    [JwtAuthorizationFilter]
    [RoutePrefix("api/lectura")]
    public class LecturaController : ApiController
    {
        private readonly ReadingAndProcess _readingAndProcess;
        private readonly ILogger _logger = Log.ForContext<LecturaController>();

        /// <summary>
        /// Constructor del controlador de lecturas
        /// </summary>
        /// <param name="readingAndProcess">Instancia del proceso de lectura y procesamiento</param>
        public LecturaController(ReadingAndProcess readingAndProcess)
        {
            _readingAndProcess = readingAndProcess;
        }

        /// <summary>
        /// Agrega una lista de lecturas RFID al sistema
        /// </summary>
        /// <param name="lecturas_Mdl">Lista de lecturas RFID a procesar</param>
        /// <returns>Resultado del proceso de guardado</returns>
        /// <response code="200">Lecturas guardadas correctamente</response>
        /// <response code="400">Error en la solicitud o datos inválidos</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("Agregar")]
        public IHttpActionResult Add(List<Lecturas_mdl> lecturas_Mdl)
        {
            try
            {
                _logger.Information("Iniciando proceso de agregar lecturas. Cantidad: {CantidadLecturas}", lecturas_Mdl?.Count ?? 0);

                if (!ModelState.IsValid)
                {
                    _logger.Warning("Modelo inválido al agregar lecturas");
                    return BadRequest(ModelState);
                }

                foreach (var lectura in lecturas_Mdl)
                {
                    _logger.Debug("Procesando lectura con Folio: {Folio}", lectura.Proceso?.FOL_Folio);
                    var resultado = _readingAndProcess.Execute(lectura);

                    if (!resultado)
                    {
                        _logger.Error("Error al guardar la lectura con Folio: {Folio}", lectura.Proceso?.FOL_Folio);
                        return BadRequest("Error al guardar la lectura");
                    }
                }

                _logger.Information("Lecturas guardadas correctamente");
                return Ok("Lectura guardada correctamente");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al procesar las lecturas");
                return BadRequest(ex.Message);
            }
        }
    }
}
