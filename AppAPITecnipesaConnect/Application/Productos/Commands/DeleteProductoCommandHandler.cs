using System;
using System.Threading;
using System.Threading.Tasks;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using MediatR;
using Serilog;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class DeleteProductoCommandHandler : IRequestHandler<DeleteProductoCommand, bool>
    {
        private readonly IProductoRepository _productoRepository;
        private readonly ILogger _logger;

        public DeleteProductoCommandHandler(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
            _logger = Log.ForContext<DeleteProductoCommandHandler>();
        }

        public async Task<bool> Handle(DeleteProductoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando eliminación del producto con ID: {Id}", request.Id);
                await _productoRepository.DeleteAsync(request.Id);
                _logger.Information("Producto eliminado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al eliminar el producto con ID: {Id}", request.Id);
                return false;
            }
        }
    }
} 