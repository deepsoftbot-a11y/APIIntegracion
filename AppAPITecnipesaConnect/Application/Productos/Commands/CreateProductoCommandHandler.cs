using MediatR;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using Serilog;
using System.Threading.Tasks;
using System.Threading;
using System;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class CreateProductoCommandHandler : IRequestHandler<CreateProductoCommand, bool>
    {
        private readonly IProductoRepository _productoRepository;
        private readonly MapProductos _mapProductos;
        private readonly ILogger _logger;

        public CreateProductoCommandHandler(IProductoRepository productoRepository, MapProductos mapProductos)
        {
            _productoRepository = productoRepository;
            _mapProductos = mapProductos;
            _logger = Log.ForContext<CreateProductoCommandHandler>();
        }

        public async Task<bool> Handle(CreateProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando creación de nuevo producto");
                
                var productoEntity = _mapProductos.MapToEntity(request.Producto, request.UsuClave);
                var producto = await _productoRepository.AddAsync(productoEntity);
                
                if (producto != null)
                {
                    _logger.Information("Producto creado exitosamente");
                    return true;
                }
                
                _logger.Warning("No se pudo crear el producto");
                return false;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el producto");
                throw;
            }
        }
    }
} 