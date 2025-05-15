using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Serilog;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Mapper;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;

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

                //var productosClave = _productoRepository.GetAll();

                if (productosClave == null)
                {
                    _logger.Warning("No se encontraron productos clave en la base de datos");
                    throw new Exception("No se encontraron productos clave.");
                }

                _logger.Debug("Obtenidos {Cantidad} productos clave de la base de datos", productosClave?.Count() ?? 0);

                var allProductos = new List<ProductoDto>();
                int productosEPC = 0;
                int productosTID = 0;

                foreach (var item in productosClave)
                {
                    if (item.TOR_Clave != "NS")
                    {
                        // Se obtiene el producto EPC
                        var productosEPCList = item.RFID_ARTICULO_EPC.ToList();
                        if (productosEPCList != null)
                        {
                            // Se mapean los productos EPC
                            var productosEPCMapped = _mapProductos.CombinarListaConObjeto(productosEPCList, item);
                            allProductos.AddRange(productosEPCMapped);
                            productosEPC += productosEPCMapped.Count;



                            _logger.Debug("Mapeados {Cantidad} productos EPC para el producto clave {ProductoClave}",
                                productosEPCMapped.Count, item.ART_Clave);
                        }
                    }
                    else
                    {
                        // Se obtiene el producto TID
                        var productosTIDList = item.RFID_TID.ToList();
                        if (productosTIDList != null)
                        {
                            // Se mapean los productos TID
                            var productosTIDMapped = _mapProductos.CombinarListaConObjeto(productosTIDList, item);
                            allProductos.AddRange(productosTIDMapped);
                            productosTID += productosTIDMapped.Count;
                            _logger.Debug("Mapeados {Cantidad} productos TID para el producto clave {ProductoClave}",
                                productosTIDMapped.Count, item.ART_Clave);
                        }
                    }
                }

                _logger.Information("Mapeo completado. Total productos: {TotalProductos} (EPC: {ProductosEPC}, TID: {ProductosTID})",
                    allProductos.Count, productosEPC, productosTID);

                return allProductos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener los productos");
                throw;
            }
        }
    }
} 