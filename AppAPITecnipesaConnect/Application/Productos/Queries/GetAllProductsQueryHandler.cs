using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Productos.Queries
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, IEnumerable<ProductoDto>>
    {
        private readonly IProductoRepository _productoRepository;
        private readonly MapProductos _mapProductos;
        private readonly ILogger _logger;

        public GetAllProductsQueryHandler(IProductoRepository productoRepository, MapProductos mapProductos)
        {
            _productoRepository = productoRepository;
            _logger = Log.ForContext<GetAllProductsQueryHandler>();
            _mapProductos = mapProductos;
        }

        public async Task<IEnumerable<ProductoDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Obteniendo todos los productos");

                var productosClave = await _productoRepository.GetAllAsync();

                if (productosClave == null || !productosClave.Any())
                {
                    _logger.Warning("No se encontraron productos clave en la base de datos");
                    return Enumerable.Empty<ProductoDto>();
                }

                _logger.Debug("Obtenidos {Cantidad} productos clave de la base de datos", productosClave?.Count() ?? 0);

                var allProductos = new List<ProductoDto>();
                int productosEPC = 0;
                int productosTID = 0;

                foreach (var item in productosClave)
                {
                    if (item.TOR_Clave != "NS")
                    {
                        // Se procesan productos EPC
                        var cantidadEPC = ProcesarProductosEPC(item, allProductos);
                        productosEPC += cantidadEPC;
                    }
                    else
                    {
                        // Se procesan productos TID
                        var cantidadTID = ProcesarProductosTID(item, allProductos);
                        productosTID += cantidadTID;
                    }
                }

                _logger.Information("Mapeo completado. Total productos: {TotalProductos} (EPC: {ProductosEPC}, TID: {ProductosTID})",
                    allProductos.Count, productosEPC, productosTID);

                return allProductos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener y mapear los productos");
                throw new Exception("Error al procesar los productos. Revise los logs para más detalles.", ex);
            }
        }

        /// <summary>
        /// Procesa productos EPC de manera segura
        /// </summary>
        private int ProcesarProductosEPC(RFID_ARTICULO item, List<ProductoDto> listaDestino)
        {
            if (item.RFID_ARTICULO_EPC == null || !item.RFID_ARTICULO_EPC.Any())
            {
                return 0;
            }

            var productosEPCList = item.RFID_ARTICULO_EPC.ToList();
            var productosEPCMapped = _mapProductos.MapearListaEPC(productosEPCList);

            if (productosEPCMapped == null || !productosEPCMapped.Any())
            {
                return 0;
            }

            listaDestino.AddRange(productosEPCMapped);

            _logger.Debug("Mapeados {Cantidad} productos EPC para el producto clave {ProductoClave}",
                productosEPCMapped.Count, item.ART_Clave);

            return productosEPCMapped.Count;
        }

        /// <summary>
        /// Procesa productos TID de manera segura
        /// </summary>
        private int ProcesarProductosTID(RFID_ARTICULO item, List<ProductoDto> listaDestino)
        {
            if (item.RFID_TID == null || !item.RFID_TID.Any())
            {
                return 0;
            }

            var productosTIDList = item.RFID_TID.ToList();
            var productosTIDMapped = _mapProductos.MapearListaTID(productosTIDList);

            if (productosTIDMapped == null || !productosTIDMapped.Any())
            {
                return 0;
            }

            listaDestino.AddRange(productosTIDMapped);

            _logger.Debug("Mapeados {Cantidad} productos TID para el producto clave {ProductoClave}",
                productosTIDMapped.Count, item.ART_Clave);

            return productosTIDMapped.Count;
        }
    }
}