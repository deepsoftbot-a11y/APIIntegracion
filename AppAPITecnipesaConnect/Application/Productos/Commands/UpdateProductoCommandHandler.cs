using MediatR;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using Serilog;
using System.Threading.Tasks;
using System.Threading;
using System;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class UpdateProductoCommandHandler : IRequestHandler<UpdateProductoCommand, bool>
    {
        private readonly IProductoRepository _productoRepository;
        private readonly MapProductos _mapProductos;
        private readonly ILogger _logger;

        public UpdateProductoCommandHandler(IProductoRepository productoRepository, MapProductos mapProductos)
        {
            _productoRepository = productoRepository;
            _mapProductos = mapProductos;
            _logger = Log.ForContext<UpdateProductoCommandHandler>();
        }

        public async Task<bool> Handle(UpdateProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando actualización del producto con clave {Clave}", request.Producto.Clave);
                
                // Obtener la entidad existente
                var productoExistente = await _productoRepository.GetByClaveAsync(request.Producto.Clave);
                if (productoExistente == null)
                {
                    _logger.Warning("Producto con clave {Clave} no encontrado", request.Producto.Clave);
                    return false;
                }
                
                // Mapear los datos de actualización a la entidad existente
                _mapProductos.MapToExistingEntity(productoExistente, request.Producto);
                
                // Actualizar el usuario que realizó la modificación
                productoExistente.USU_Clave = request.UsuClave;
                
                await _productoRepository.UpdateAsync(productoExistente);
                
                _logger.Information("Producto actualizado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el producto");
                throw;
            }
        }
    }
} 