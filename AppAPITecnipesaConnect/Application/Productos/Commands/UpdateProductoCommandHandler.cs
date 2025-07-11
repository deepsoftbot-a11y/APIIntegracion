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
                
                var productoEntity = _mapProductos.MapToEntity(request.Producto, request.UsuClave);
                await _productoRepository.UpdateAsync(productoEntity);
                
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