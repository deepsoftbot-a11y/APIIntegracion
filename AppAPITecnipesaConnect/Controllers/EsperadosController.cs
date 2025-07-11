using AppAPITecnipesaConnect.Application.Esperados.Commands.CreateEsperados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadoById;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadosByFolio;
using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Validators;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using FluentValidation;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    /// <summary>
    /// Controlador para gestionar los esperados
    /// </summary>
    [JwtAuthorizationFilter]
    [RoutePrefix("api/esperados")]
    public class EsperadosController : ApiController
    {
        private readonly ICreateEsperadosCommand _createEsperadosCommand;
        private readonly IGetEsperadosByFolioQuery _getEsperadosByFolioQuery;
        private readonly IGetEsperadoByIdQuery _getEsperadoByIdQuery;
        private readonly IValidator<EsperadoCreateDto> _validator;
        private readonly ILogger _logger = Log.ForContext<EsperadosController>();
        private static readonly Regex FolioRegex = new Regex(@"^[A-Za-z0-9-]+$", RegexOptions.Compiled);

        public EsperadosController(
            ICreateEsperadosCommand createEsperadosCommand,
            IGetEsperadosByFolioQuery getEsperadosByFolioQuery,
            IGetEsperadoByIdQuery getEsperadoByIdQuery,
            IValidator<EsperadoCreateDto> validator)
        {
            _createEsperadosCommand = createEsperadosCommand ?? throw new ArgumentNullException(nameof(createEsperadosCommand));
            _getEsperadosByFolioQuery = getEsperadosByFolioQuery ?? throw new ArgumentNullException(nameof(getEsperadosByFolioQuery));
            _getEsperadoByIdQuery = getEsperadoByIdQuery ?? throw new ArgumentNullException(nameof(getEsperadoByIdQuery));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        /// <summary>
        /// Crea una lista de esperados
        /// </summary>
        /// <param name="esperados">Lista de esperados a crear</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Esperados creados exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("Crear")]
        public async Task<IHttpActionResult> CreateEsperados([FromBody] List<EsperadoCreateDto> esperados)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} esperados", esperados?.Count ?? 0);

                if (esperados == null || !esperados.Any())
                {
                    _logger.Warning("Se intentó crear una lista vacía de esperados");
                    return Content(HttpStatusCode.BadRequest, new { error = "La lista de esperados no puede estar vacía" });
                }

                // Validar DTOs en el controlador (responsabilidad correcta)
                var validationErrors = await ValidateEsperados(esperados);
                if (validationErrors.Any())
                {
                    _logger.Warning("Errores de validación en los DTOs: {Errores}", string.Join(", ", validationErrors));
                    return Content(HttpStatusCode.BadRequest, new { errors = validationErrors });
                }

                var (success, errors) = await _createEsperadosCommand.Execute(esperados);
                
                if (!success)
                {
                    _logger.Warning("Error al crear esperados: {Errores}", string.Join(", ", errors));
                    return Content(HttpStatusCode.BadRequest, new { errors });
                }

                _logger.Information("Esperados creados exitosamente");
                return Ok(new { message = "Esperados creados exitosamente" });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error inesperado al crear esperados");
                return InternalServerError();
            }
        }

        /// <summary>
        /// Valida la lista de esperados usando FluentValidation
        /// </summary>
        /// <param name="esperados">Lista de esperados a validar</param>
        /// <returns>Lista de errores de validación</returns>
        private async Task<List<string>> ValidateEsperados(List<EsperadoCreateDto> esperados)
        {
            var validationErrors = new List<string>();
            
            foreach (var esperado in esperados)
            {
                var validationResult = await _validator.ValidateAsync(esperado);
                if (!validationResult.IsValid)
                {
                    validationErrors.AddRange(validationResult.Errors.Select(e => e.ErrorMessage));
                }
            }

            return validationErrors;
        }

        /// <summary>
        /// Obtiene los esperados por IdLectura
        /// </summary>
        /// <param name="IdLectura">IdLectura a buscar</param>
        /// <returns>Lista de esperados encontrados</returns>
        /// <response code="200">Esperados encontrados exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarPorIdLectura")]
        public async Task<IHttpActionResult> GetByFolio(string IdLectura)
        {
            try
            {
                _logger.Information("Buscando esperados para el folio: {Folio}", IdLectura);

                if (string.IsNullOrEmpty(IdLectura))
                {
                    _logger.Warning("Se intentó buscar con un IdLectura vacío");
                    return Content(HttpStatusCode.BadRequest, new { error = "El IdLectura no puede estar vacío" });
                }

                if (!FolioRegex.IsMatch(IdLectura))
                {
                    _logger.Warning("Formato de IdLectura inválido: {Folio}", IdLectura);
                    return Content(HttpStatusCode.BadRequest, new { error = "El formato del IdLectura no es válido. Solo se permiten letras, números y guiones" });
                }

                var esperados = await _getEsperadosByFolioQuery.Execute(IdLectura);

                if (esperados == null || !esperados.Any())
                {
                    _logger.Information("No se encontraron esperados para el IdLectura: {Folio}", IdLectura);
                    return NotFound();
                }

                _logger.Information("Se encontraron {Cantidad} esperados para el IdLectura: {Folio}", esperados.Count, IdLectura);
                return Ok(esperados);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error inesperado al buscar esperados por IdLectura: {Folio}", IdLectura);
                return InternalServerError();
            }
        }

        /// <summary>
        /// Obtiene un esperado por su ID
        /// </summary>
        /// <param name="id">ID del esperado</param>
        /// <returns>Esperado encontrado</returns>
        /// <response code="200">Esperado encontrado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("ListarPorId")]
        public async Task<IHttpActionResult> GetById(int id)
        {
            try
            {
                _logger.Information("Buscando esperado con ID: {Id}", id);

                if (id <= 0)
                {
                    _logger.Warning("Se intentó buscar con un ID inválido: {Id}", id);
                    return Content(HttpStatusCode.BadRequest, new { error = "El ID debe ser mayor que cero" });
                }

                var esperado = await _getEsperadoByIdQuery.Execute(id);

                if (esperado == null)
                {
                    _logger.Information("No se encontró el esperado con ID: {Id}", id);
                    return NotFound();
                }

                _logger.Information("Esperado encontrado con ID: {Id}", id);
                return Ok(esperado);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error inesperado al buscar esperado con ID: {Id}", id);
                return InternalServerError();
            }
        }
    }
} 