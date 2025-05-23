using AppAPITecnipesaConnect.Application.Esperados.Commands.CreateEsperados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadoById;
using AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadosByFolio;
using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Http;
using Serilog;

namespace AppAPITecnipesaConnect.Controllers
{
    /// <summary>
    /// Controlador para gestionar los esperados
    /// </summary>
    public class EsperadosController : ApiController
    {
        private readonly ICreateEsperadosCommand _createEsperadosCommand;
        private readonly IGetEsperadosByFolioQuery _getEsperadosByFolioQuery;
        private readonly IGetEsperadoByIdQuery _getEsperadoByIdQuery;
        private readonly ILogger _logger = Log.ForContext<EsperadosController>();
        private static readonly Regex FolioRegex = new Regex(@"^[A-Za-z0-9-]+$", RegexOptions.Compiled);

        public EsperadosController(
            ICreateEsperadosCommand createEsperadosCommand,
            IGetEsperadosByFolioQuery getEsperadosByFolioQuery,
            IGetEsperadoByIdQuery getEsperadoByIdQuery)
        {
            _createEsperadosCommand = createEsperadosCommand ?? throw new ArgumentNullException(nameof(createEsperadosCommand));
            _getEsperadosByFolioQuery = getEsperadosByFolioQuery ?? throw new ArgumentNullException(nameof(getEsperadosByFolioQuery));
            _getEsperadoByIdQuery = getEsperadoByIdQuery ?? throw new ArgumentNullException(nameof(getEsperadoByIdQuery));
        }

        /// <summary>
        /// Crea una lista de esperados
        /// </summary>
        /// <param name="esperados">Lista de esperados a crear</param>
        /// <returns>Resultado de la operación</returns>
        [HttpPost]
        [Route("Api/Esperados/ActualizarValidador")]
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
        /// Obtiene los esperados por folio
        /// </summary>
        /// <param name="folio">Folio a buscar</param>
        /// <returns>Lista de esperados encontrados</returns>
        [HttpGet]
        public async Task<IHttpActionResult> GetByFolio(string folio)
        {
            try
            {
                _logger.Information("Buscando esperados para el folio: {Folio}", folio);

                if (string.IsNullOrEmpty(folio))
                {
                    _logger.Warning("Se intentó buscar con un folio vacío");
                    return Content(HttpStatusCode.BadRequest, new { error = "El folio no puede estar vacío" });
                }

                if (!FolioRegex.IsMatch(folio))
                {
                    _logger.Warning("Formato de folio inválido: {Folio}", folio);
                    return Content(HttpStatusCode.BadRequest, new { error = "El formato del folio no es válido. Solo se permiten letras, números y guiones" });
                }

                var esperados = await _getEsperadosByFolioQuery.Execute(folio);

                if (esperados == null || !esperados.Any())
                {
                    _logger.Information("No se encontraron esperados para el folio: {Folio}", folio);
                    return NotFound();
                }

                _logger.Information("Se encontraron {Cantidad} esperados para el folio: {Folio}", esperados.Count, folio);
                return Ok(esperados);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error inesperado al buscar esperados por folio: {Folio}", folio);
                return InternalServerError();
            }
        }

        /// <summary>
        /// Obtiene un esperado por su ID
        /// </summary>
        /// <param name="id">ID del esperado</param>
        /// <returns>Esperado encontrado</returns>
        [HttpGet]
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