using System;
using System.Threading.Tasks;
using System.Web.Http;
using AppAPITecnipesaConnect.Application.Productos.Queries;
using AppAPITecnipesaConnect.Application.Productos.Commands;
using MediatR;
using Serilog;
using System.Linq;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using System.Collections.Generic;
using FluentValidation;
using System.Net;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using AppAPITecnipesaConnect.Domain.Productos.Validators;

namespace AppAPITecnipesaConnect.Controllers
{
    /// <summary>
    /// Controlador para la gestión de productos
    /// </summary>
    [JwtAuthorizationFilter]
    [RoutePrefix("api/producto")]
    public class ProductoController : ApiController
    {
        private readonly IMediator _mediator;
        private readonly ILogger _logger;
        private readonly IValidator<ProductoAddDto> _productoValidator;
        private readonly IValidator<ProductoUpdateDto> _productoUpdateValidator;
        private readonly IValidator<AgregarOrdenamientoDto> _ordenamientoValidator;

        /// <summary>
        /// Constructor del controlador de productos
        /// </summary>
        /// <param name="mediator">Instancia de MediatR para el manejo de comandos y consultas</param>
        /// <param name="productoValidator">Validador de productos</param>
        /// <param name="productoUpdateValidator">Validador de productos para actualización</param>
        /// <param name="ordenamientoValidator">Validador de ordenamientos</param>
        public ProductoController(
            IMediator mediator,
            IValidator<ProductoAddDto> productoValidator,
            IValidator<ProductoUpdateDto> productoUpdateValidator,
            IValidator<AgregarOrdenamientoDto> ordenamientoValidator)
        {
            _mediator = mediator;
            _logger = Log.ForContext<ProductoController>();
            _productoValidator = productoValidator;
            _productoUpdateValidator = productoUpdateValidator;
            _ordenamientoValidator = ordenamientoValidator;
        }

        /// <summary>
        /// Listar todos los productos disponibles
        /// </summary>
        /// <returns>Lista de productos con sus detalles</returns>
        /// <response code="200">Lista de productos obtenida exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpGet]
        [Route("Listar")]
        //[AllowAnonymous]
        public async Task<IHttpActionResult> Get()
        {
            try
            {
                _logger.Information("Iniciando obtención de todos los productos");

                var query = new GetAllProductsQuery();
                var productos = await _mediator.Send(query);

                _logger.Information("Se encontraron {Cantidad} productos", productos?.Count() ?? 0);
                return Ok(productos);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener productos");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Crea un nuevo producto
        /// </summary>
        /// <param name="producto">Datos del producto a crear</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Producto creado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("Crear")]
        public async Task<IHttpActionResult> Create([FromBody] ProductoAddDto producto)
        {
            try
            {
                _logger.Information("Iniciando creación de nuevo producto");

                var validationResult = await _productoValidator.ValidateAsync(producto);
                if (!validationResult.IsValid)
                {
                    _logger.Warning("Validación fallida: {Errores}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                    return BadRequest(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                }

                // Obtener el usuario actual desde el token JWT
                var usuClave = UserHelper.GetCurrentUserId(this);
                if (string.IsNullOrEmpty(usuClave))
                {
                    _logger.Warning("No se pudo obtener el usuario del token JWT");
                    return BadRequest("No se pudo identificar al usuario");
                }

                var command = new CreateProductoCommand(producto, usuClave);
                var result = await _mediator.Send(command);

                if (result)
                {
                    _logger.Information("Producto creado exitosamente por el usuario: {Usuario}", usuClave);
                    return Ok();
                }

                _logger.Warning("No se pudo crear el producto");
                return BadRequest("No se pudo crear el producto");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el producto");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Agregar un nuevo ordenamiento de producto
        /// </summary>
        /// <param name="Ordenamineto">Datos del producto a crear</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Producto creado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("Agregar")]
        public async Task<IHttpActionResult> AgregarOrdenamiento([FromBody] AgregarOrdenamientoDto Ordenamineto)
        {
            try
            {
                _logger.Information("Iniciando agregar ordenamiento");

                var validationResult = await _ordenamientoValidator.ValidateAsync(Ordenamineto);

                if (!validationResult.IsValid)
                {
                    _logger.Warning("Validación fallida: {Errores}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                    return BadRequest(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                }

                // Obtener el usuario actual desde el token JWT
                var usuClave = UserHelper.GetCurrentUserId(this);
                if (string.IsNullOrEmpty(usuClave))
                {
                    _logger.Warning("No se pudo obtener el usuario del token JWT");
                    return BadRequest("No se pudo identificar al usuario");
                }

                var command = new AgregarOrdenamientoCommand(Ordenamineto, usuClave);
                var result = await _mediator.Send(command);

                if (result)
                {
                    _logger.Information("Ordenamiento agregado exitosamente por el usuario: {Usuario}", usuClave);
                    return Ok();
                }

                _logger.Warning("No se pudo agregar el Ordenamiento");
                return BadRequest("No se pudo agregar el Ordenamiento");

            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el ordenamiento de producto");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Crea múltiples productos
        /// </summary>
        /// <param name="productos">Lista de productos a crear</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Productos creados exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPost]
        [Route("CrearBulk")]
        public async Task<IHttpActionResult> CreateBulk([FromBody] List<ProductoAddDto> productos)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} productos", productos?.Count ?? 0);
                
                // Validar cada producto
                var errores = new List<string>();
                foreach (var producto in productos)
                {
                    var validationResult = await _productoValidator.ValidateAsync(producto);
                    if (!validationResult.IsValid)
                    {
                        errores.AddRange(validationResult.Errors.Select(e => e.ErrorMessage));
                    }
                }

                if (errores.Any())
                {
                    _logger.Warning("Validación fallida para {Cantidad} productos", errores.Count);
                    return Content(HttpStatusCode.BadRequest, new { Errores = errores });
                }

                // Obtener el usuario actual desde el token JWT
                var usuClave = UserHelper.GetCurrentUserId(this);
                if (string.IsNullOrEmpty(usuClave))
                {
                    _logger.Warning("No se pudo obtener el usuario del token JWT");
                    return BadRequest("No se pudo identificar al usuario");
                }
                
                var command = new CreateProductosBulkCommand(productos, usuClave);
                var result = await _mediator.Send(command);
                
                if (result)
                {
                    _logger.Information("Productos creados exitosamente por el usuario: {Usuario}", usuClave);
                    return Ok();
                }

                _logger.Warning("No se pudieron crear los productos");
                return BadRequest("No se pudieron crear los productos");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear los productos");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Actualiza un producto existente
        /// </summary>
        /// <param name="producto">Datos del producto a actualizar</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Producto actualizado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="404">Producto no encontrado</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpPut]
        [Route("Actualizar")]
        public async Task<IHttpActionResult> Update([FromBody] ProductoUpdateDto producto)
        {
            try
            {
                _logger.Information("Iniciando actualización del producto con clave: {Clave}", producto?.Clave);

                var validationResult = await _productoUpdateValidator.ValidateAsync(producto);
                if (!validationResult.IsValid)
                {
                    _logger.Warning("Validación fallida: {Errores}", string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                    return BadRequest(string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage)));
                }

                // Obtener el usuario actual desde el token JWT
                var usuClave = UserHelper.GetCurrentUserId(this);
                if (string.IsNullOrEmpty(usuClave))
                {
                    _logger.Warning("No se pudo obtener el usuario del token JWT");
                    return BadRequest("No se pudo identificar al usuario");
                }

                var command = new UpdateProductoCommand(producto, usuClave);
                var result = await _mediator.Send(command);

                if (result)
                {
                    _logger.Information("Producto actualizado exitosamente por el usuario: {Usuario}", usuClave);
                    return Ok(new { Message = "Producto actualizado exitosamente" });
                }
                
                _logger.Warning("No se pudo actualizar el producto con clave: {Clave}", producto?.Clave);
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el producto");
                return BadRequest(ex.Message);
            }
        }

        /// <summary>
        /// Elimina un producto existente
        /// </summary>
        /// <param name="id">ID del producto a eliminar</param>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Producto eliminado exitosamente</response>
        /// <response code="400">Error en la solicitud</response>
        /// <response code="500">Error interno del servidor</response>
        /// <response code="401">No autorizado</response>
        [HttpDelete]
        [Route("Eliminar")]
        public async Task<IHttpActionResult> Delete(string id)
        {
            try
            {
                _logger.Information("Iniciando eliminación del producto con ID: {Id}", id);

                var command = new DeleteProductoCommand(id);
                var result = await _mediator.Send(command);

                if (result)
                {
                    _logger.Information("Producto eliminado exitosamente");
                    return Ok();
                }

                _logger.Warning("No se pudo eliminar el producto");
                return BadRequest("No se pudo eliminar el producto");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al eliminar el producto");
                return BadRequest(ex.Message);
            }
        }
    }
}
