using MediatR;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using Serilog;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.Linq;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class CreateProductosBulkCommandHandler : IRequestHandler<CreateProductosBulkCommand, bool>
    {
        private readonly IProductoRepository _productoRepository;
        private readonly MapProductos _mapProductos;
        private readonly ILogger _logger;

        public CreateProductosBulkCommandHandler(IProductoRepository productoRepository, MapProductos mapProductos)
        {
            _productoRepository = productoRepository;
            _mapProductos = mapProductos;
            _logger = Log.ForContext<CreateProductosBulkCommandHandler>();
        }

        public async Task<bool> Handle(CreateProductosBulkCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} productos", request.Productos?.Count ?? 0);
                
                var productosEntity = _mapProductos.MapToEntityList(request.Productos, request.UsuClave);
                var productosCreados = await _productoRepository.AddListAsync(productosEntity);
                
                if (productosCreados != null && productosCreados.Any())
                {
                    _logger.Information("Productos creados exitosamente");
                    return true;
                }
                
                _logger.Warning("No se pudieron crear los productos");
                return false;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear los productos");
                throw;
            }
        }
    }
} 