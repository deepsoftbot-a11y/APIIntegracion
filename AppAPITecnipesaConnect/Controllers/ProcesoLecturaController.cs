using AppAPITecnipesaConnect.Applicacion.Lecturas;
using AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands;
using AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Queries;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Validators;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    [JwtAuthorizationFilter]
    [RoutePrefix("api/ProcesoLectura")]
    public class ProcesoLecturaController : ApiController
    {
        private readonly ReadProceso _getProceso;
        private readonly ReadFaltantes _getFaltantes;
        private readonly IMediator _mediator;
        private readonly IProcesoLecturasRepository _ProcesoLecturasRepository;
        private readonly ILogger _logger = Log.ForContext<ProcesoLecturaController>();

        public ProcesoLecturaController(ReadProceso getProceso, ReadFaltantes getFaltantes, IMediator mediator, IProcesoLecturasRepository ProcesoLecturasRepository)
        {
            _getProceso = getProceso;
            _getFaltantes = getFaltantes;
            _mediator = mediator;
            _ProcesoLecturasRepository = ProcesoLecturasRepository;
        }

        /// <summary>
        /// Obtiene un proceso de lectura por su identificador único.
        /// </summary>
        /// <param name="id">Identificador único del proceso de lectura</param>
        /// <returns>Detalle del proceso de lectura</returns>
        /// <response code="200">Proceso de lectura encontrado exitosamente</response>
        /// <response code="404">No se encontró el proceso de lectura</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarPorId")]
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

        /// <summary>
        /// Obtiene los procesos de lectura filtrados por ubicación (instalación, almacén y zona).
        /// </summary>
        /// <param name="Instalacion">Nombre de la instalación</param>
        /// <param name="Almacen">Nombre del almacén</param>
        /// <param name="Zona">Nombre de la zona</param>
        /// <returns>Lista de procesos de lectura</returns>
        /// <response code="200">Procesos de lectura obtenidos exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarPorUbicacion")]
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

        /// <summary>
        /// Obtiene los procesos de lectura filtrados por ubicación (instalación, almacén y zona) o por identificador único. Bulding
        /// </summary>
        /// <param name="ID_Lectura">Identificador único del proceso de lectura</param>
        /// <param name="Instalacion">Nombre de la instalación</param>
        /// <param name="Almacen">Nombre del almacén</param>
        /// <param name="Zona">Nombre de la zona</param>
        /// <returns>Lista de procesos de lectura</returns>
        /// <response code="200">Procesos de lectura obtenidos exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarPorIdOUbicacion")]
        public IHttpActionResult GetByIdOrUbicacion(string ID_Lectura = null, string Instalacion = null, string Almacen = null, string Zona = null)
        {
            try
            {
                ResultDto resultDto;
                var resultado = _ProcesoLecturasRepository.GetByIdOrUbicacion(ID_Lectura, Instalacion, Almacen, Zona, out resultDto);

                if (resultado != null)
                    return Ok(resultado);

                if (resultDto != null)
                    return Content(System.Net.HttpStatusCode.BadRequest, resultDto);

                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al buscar el proceso de lectura con ID: {Id}", ID_Lectura);
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Obtiene la lista de faltantes para una lectura específica.
        /// </summary>
        /// <param name="idLectura">Identificador de la lectura</param>
        /// <returns>Lista de faltantes asociados a la lectura</returns>
        /// <response code="200">Faltantes obtenidos exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarFaltantes")]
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

        /// <summary>
        /// Crea un nuevo proceso de lectura.
        /// </summary>
        /// <param name="dto">Datos para la creación del proceso de lectura</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Proceso de lectura creado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("Crear")]
        public async Task<IHttpActionResult> Create([FromBody] ProcesoLecturaCreateDto dto)
        {
            try
            {
                _logger.Information("Iniciando creación de proceso de lectura");

                // Validar el DTO en el controlador (consistente con otros controladores)
                var validator = new ProcesoLecturaCreateDtoValidator();
                var validationResult = await validator.ValidateAsync(dto);
                
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    _logger.Warning("Validación fallida: {Errores}", errors);
                    return BadRequest(errors);
                }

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

        /// <summary>
        /// Actualiza el estatus de un proceso de lectura existente.
        /// </summary>
        /// <param name="dto">Datos para la actualización del estatus</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Estatus actualizado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPut]
        [Route("Actualizar")]
        public async Task<IHttpActionResult> UpdateProceso([FromBody] UpdateProcesoLecturaEstatusDto dto)
        {
            try
            {
                _logger.Information("Iniciando actualización de estatus para proceso de lectura: {IdLectura}", dto.ID_Lectura);

                // Validar el DTO en el controlador (consistente con otros controladores)
                var validator = new UpdateProcesoLecturaEstatusDtoValidator();
                var validationResult = await validator.ValidateAsync(dto);
                
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    _logger.Warning("Validación fallida: {Errores}", errors);
                    return BadRequest(errors);
                }

                var command = new UpdateProcesoLecturaEstatusCommand(dto);                
                var result = await _mediator.Send(command);

                if (!result.Success)
                {
                    var errorResponse = new
                    {
                        Success = result.Success,
                        Message = result.Message,
                        Warnings = result.Warnings
                    };
                    return Content(System.Net.HttpStatusCode.BadRequest, errorResponse);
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
