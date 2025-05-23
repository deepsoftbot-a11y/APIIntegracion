using AppAPITecnipesaConnect.Applicacion.Lecturas;
using System;
using System.Web.Http;
using Serilog;
using AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands;
using MediatR;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using System.Linq;
using AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Queries;
using System.Threading.Tasks;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Validators;

namespace AppAPITecnipesaConnect.Controllers
{
    public class ProcesoLecturaController : ApiController
    {
        private readonly ReadProceso _getProceso;
        private readonly ReadFaltantes _getFaltantes;
        private readonly IMediator _mediator;
        private readonly ILogger _logger = Log.ForContext<ProcesoLecturaController>();

        public ProcesoLecturaController(ReadProceso getProceso, ReadFaltantes getFaltantes, IMediator mediator)
        {
            _getProceso = getProceso;
            _getFaltantes = getFaltantes;
            _mediator = mediator;
        }
        // GET: api/ProcesoLectura
        [HttpGet]
        [Route("api/ProcesoLectura/InformacionUbicacion")]
        public IHttpActionResult GetByUbicacion(string Instalacion, string Almacen, string Zona)
        {
            try
            {
                _logger.Information("Obteniendo procesos de lectura para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);

                var procesosLectura = _getProceso.AllProcesosByUbicacion(Instalacion, Almacen, Zona);
                
                _logger.Information("Se encontraron {Cantidad} procesos de lectura", procesosLectura?.Count ?? 0);
                return Ok(procesosLectura);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener procesos de lectura para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);
                return BadRequest(ex.Message);
            }
        }
        // GET: api/ProcesoLectura/Faltantes
        [HttpGet]
        [Route("api/ProcesoLectura/Faltantes")]
        public IHttpActionResult Faltantes(string idLectura)
        {
            try
            {
                _logger.Information("Obteniendo faltantes para lectura ID: {IdLectura}", idLectura);
                
                var faltantes = _getFaltantes.AllFaltantes(idLectura);
                
                _logger.Information("Se encontraron {Cantidad} faltantes para la lectura {IdLectura}", 
                    faltantes?.Count ?? 0, idLectura);
                return Ok(faltantes);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener faltantes para lectura ID: {IdLectura}", idLectura);
                return BadRequest(ex.Message);
            }
        }

        // POST: api/ProcesoLectura
        [HttpPost]
        [Route("api/ProcesoLectura/Creacion")]
        public async Task<IHttpActionResult> Create([FromBody] ProcesoLecturaCreateDto dto)
        {
            try
            {
                _logger.Information("Iniciando creación de proceso de lectura");
                var command = new CreateProcesoLecturaCommand(dto);
                var result = await _mediator.Send(command);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el proceso de lectura");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        [Route("api/ProcesoLectura/InformacionIdentificacion")]
        public async Task<IHttpActionResult> GetById(string id)
        {
            try
            {
                _logger.Information("Buscando proceso de lectura con ID: {Id}", id);
                var query = new GetProcesoLecturaByIdQuery(id);
                var result = await _mediator.Send(query);

                if (result == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {Id}", id);
                    return NotFound();
                }

                _logger.Information("Proceso de lectura encontrado exitosamente");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al buscar el proceso de lectura con ID: {Id}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut]
        [Route("api/ProcesoLectura/Control")]
        public async Task<IHttpActionResult> UpdateEstatus([FromBody] UpdateProcesoLecturaEstatusDto dto)
        {
            try
            {
                _logger.Information("Iniciando actualización de estatus para proceso de lectura: {IdLectura}", dto.ID_Lectura);
                var command = new UpdateProcesoLecturaEstatusCommand(dto);
                var result = await _mediator.Send(command);

                if (!result.Success)
                {
                    return BadRequest(result.Message);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el estatus del proceso de lectura: {IdLectura}", dto.ID_Lectura);
                return BadRequest(ex.Message);
            }
        }
    }
}
