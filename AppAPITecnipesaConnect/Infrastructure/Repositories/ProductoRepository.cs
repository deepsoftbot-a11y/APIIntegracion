using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Threading.Tasks;
using System.Web.Configuration;

namespace AppAPITecnipesaConnect.Infrastructure.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly BD_TCEntities _context;
        private readonly ILogger _logger;

        public ProductoRepository(BD_TCEntities context)
        {
            _context = context;
            _logger = Log.ForContext<ProductoRepository>();
        }

        public async Task<IEnumerable<RFID_ARTICULO>> GetAllAsync()
        {
            try
            {
                _logger.Information("Iniciando obtención de todos los productos desde la base de datos");
                
                var productos = await _context.RFID_ARTICULO.ToListAsync();
                
                _logger.Information("Obtenidos {Cantidad} productos de la base de datos", productos?.Count() ?? 0);
                
                return productos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener todos los productos desde la base de datos");
                throw new Exception("Error al obtener los productos por clave: " + ex.Message);
            }
        }
        
        /// <summary>
        /// Busca información de un producto en base a los parámetros proporcionados en el DTO.
        /// 
        /// El método realiza la búsqueda en dos etapas:
        /// 1. Intenta encontrar coincidencias en la tabla RFID_TID usando los parámetros relevantes (Producto, Identificador, NS, Dato1, Dato2).
        ///    Si encuentra un resultado, retorna un DTO con los datos encontrados.
        /// 2. Si no hay coincidencia en RFID_TID, busca en la tabla RFID_ARTICULO_EPC usando los parámetros (Producto, Identificador, Lote, Dato1, Dato2).
        ///    Si se proporciona el campo CAD (fecha de caducidad), filtra los resultados en memoria para comparar la fecha formateada.
        ///    Si encuentra un resultado, retorna un DTO con los datos correspondientes.
        /// 
        /// Si no se encuentra ningún resultado en ambas tablas, retorna null.
        /// 
        /// <param name="dto">Objeto EsperadoCreateDto con los parámetros de búsqueda.</param>
        /// <returns>Un objeto EsperadoCreateDto con la información encontrada, o null si no hay coincidencias.</returns>
        /// <exception cref="Exception">Lanza una excepción si el parámetro Producto es nulo o vacío.</exception>
        public EsperadoCreateDto FindByParam(EsperadoCreateDto dto)
        {
            try
            {
                _logger.Information("Iniciando búsqueda de producto por parámetros. Producto: {Producto}, Identificador: {Identificador}, NS: {NS}, Lote: {Lote}, CAD: {CAD}", 
                    dto?.Producto, dto?.Identificador, dto?.NS, dto?.Lote, dto?.CAD);

                // Validar que Clave sea obligatorio
                if (string.IsNullOrWhiteSpace(dto.Producto))
                {
                    _logger.Warning("Intento de búsqueda sin proporcionar el parámetro Producto obligatorio");
                    throw new Exception("El parámetro Clave es obligatorio.");
                }

                // Buscar primero en RFID_TID
                _logger.Debug("Buscando en tabla RFID_TID con parámetros proporcionados");
                var tidResult = _context.RFID_TID
                    .Where(t =>
                        (dto.Producto == null || dto.Producto == "" || t.TID_Asignado.Contains(dto.Producto)) &&
                        (dto.Identificador == null || dto.Identificador == "" || t.TID_Clave.Contains(dto.Identificador)) &&
                        (dto.NS == null || dto.NS == "" || t.TID_NumSerie.Contains(dto.NS)) &&
                        (dto.Dato1 == null || dto.Dato1 == "" || t.TID_Dato1.Contains(dto.Dato1)) &&
                        (dto.Dato2 == null || dto.Dato2 == "" || t.TID_Dato2.Contains(dto.Dato2))
                    )
                    .Select(t => new EsperadoCreateDto
                    {
                        Identificador = t.TID_Clave,
                        CAD = null, //Se agrego
                        Lote = null,//Se agrego
                        NS = t.TID_NumSerie,
                        Producto = t.TID_NumSerie,//Se agrego
                        Dato1 = t.TID_Dato1,
                        Dato2 = t.TID_Dato2
                    })
                    .FirstOrDefault();

                if (tidResult != null)
                {
                    _logger.Information("Producto encontrado en tabla RFID_TID. Identificador: {Identificador}", tidResult.Identificador);
                    return tidResult;
                }

                _logger.Debug("No se encontró resultado en RFID_TID, buscando en RFID_ARTICULO_EPC");

                // Si no hay resultado en TID, buscar en RFID_ARTICULO_EPC
                var epcQuery = _context.RFID_ARTICULO_EPC
                .Where(a =>
                //Se modificaron los where 
                    (dto.Producto == null || dto.Producto == "" || a.ART_Clave.Contains(dto.Producto)) &&
                    (dto.Identificador == null || dto.Identificador =="" || a.EPC_EPC.Contains(dto.Identificador)) &&
                    (dto.Lote == null || dto.Lote == "" || a.EPC_LOTE.Contains(dto.Lote)) &&
                    (dto.Dato1 == null || dto.Dato1 == "" || a.EPC_Dato1.Contains(dto.Dato1)) &&
                    (dto.Dato2 == null || dto.Dato2 == "" || a.EPC_Dato2.Contains(dto.Dato2))
                );
                //Se propesa el parametro de fecha
                if (dto.CAD != null)
                {
                    _logger.Debug("Aplicando filtro de fecha de caducidad: {CAD}", dto.CAD);
                    epcQuery = epcQuery.Where(a => a.EPC_Fec_Caducidad != null);
                }

                var epcResult = epcQuery
                    .AsEnumerable() // Trae los datos a memoria
                    .Where(a =>
                        dto.CAD == null ||
                        (a.EPC_Fec_Caducidad.HasValue &&
                        a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd").Contains(dto.CAD))
                    )
                    .Select(a => new EsperadoCreateDto
                    {
                        Identificador = a.EPC_EPC,
                        CAD = a.EPC_Fec_Caducidad.HasValue ? a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd") : null,
                        Producto = a.ART_Clave,
                        NS = null, //Se agrego
                        Lote = a.EPC_LOTE,
                        Dato1 = a.EPC_Dato1,
                        Dato2 = a.EPC_Dato2
                    })
                    .FirstOrDefault();
                
                if (epcResult != null)
                {
                    _logger.Information("Producto encontrado en tabla RFID_ARTICULO_EPC. Identificador: {Identificador}, Producto: {Producto}", 
                        epcResult.Identificador, epcResult.Producto);
                    return epcResult;
                }

                _logger.Warning("No se encontró ningún producto con los parámetros proporcionados");
                return null;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al buscar producto por parámetros. Producto: {Producto}", dto?.Producto);
                throw;
            }
        }

        /// <summary>
        /// Busca información de un producto de manera asíncrona en base a los parámetros proporcionados en el DTO.
        /// 
        /// El método realiza la búsqueda en dos etapas:
        /// 1. Intenta encontrar coincidencias en la tabla RFID_TID usando los parámetros relevantes (Producto, Identificador, NS, Dato1, Dato2).
        ///    Si encuentra un resultado, retorna un DTO con los datos encontrados.
        /// 2. Si no hay coincidencia en RFID_TID, busca en la tabla RFID_ARTICULO_EPC usando los parámetros (Producto, Identificador, Lote, Dato1, Dato2).
        ///    Si se proporciona el campo CAD (fecha de caducidad), filtra los resultados en memoria para comparar la fecha formateada.
        ///    Si encuentra un resultado, retorna un DTO con los datos correspondientes.
        /// 
        /// Si no se encuentra ningún resultado en ambas tablas, retorna null.
        /// 
        /// <param name="dto">Objeto EsperadoCreateDto con los parámetros de búsqueda.</param>
        /// <returns>Una tarea que representa la operación asíncrona, con un objeto EsperadoCreateDto con la información encontrada, o null si no hay coincidencias.</returns>
        /// <exception cref="Exception">Lanza una excepción si el parámetro Producto es nulo o vacío.</exception>
        public async Task<EsperadoCreateDto> FindByParamAsync(EsperadoCreateDto dto)
        {
            try
            {
                _logger.Information("Iniciando búsqueda asíncrona de producto por parámetros. Producto: {Producto}, Identificador: {Identificador}, NS: {NS}, Lote: {Lote}, CAD: {CAD}", 
                    dto?.Producto, dto?.Identificador, dto?.NS, dto?.Lote, dto?.CAD);

                // Validar que Clave sea obligatorio
                if (string.IsNullOrWhiteSpace(dto.Producto))
                {
                    _logger.Warning("Intento de búsqueda asíncrona sin proporcionar el parámetro Producto obligatorio");
                    throw new Exception("El parámetro Clave es obligatorio.");
                }

                // Buscar primero en RFID_TID
                _logger.Debug("Buscando asíncronamente en tabla RFID_TID con parámetros proporcionados");
                var tidResult = await _context.RFID_TID
                    .Where(t =>
                        (dto.Producto == null || dto.Producto == "" || t.TID_Asignado.Contains(dto.Producto)) &&
                        (dto.Identificador == null || dto.Identificador == "" || t.TID_Clave.Contains(dto.Identificador)) &&
                        (dto.NS == null || dto.NS == "" || t.TID_NumSerie.Contains(dto.NS)) &&
                        (dto.Dato1 == null || dto.Dato1 == "" || t.TID_Dato1.Contains(dto.Dato1)) &&
                        (dto.Dato2 == null || dto.Dato2 == "" || t.TID_Dato2.Contains(dto.Dato2))
                    )
                    .Select(t => new EsperadoCreateDto
                    {
                        Identificador = t.TID_Clave,
                        CAD = null,
                        Lote = null,
                        NS = t.TID_NumSerie,
                        Producto = t.TID_NumSerie,
                        Dato1 = t.TID_Dato1,
                        Dato2 = t.TID_Dato2
                    })
                    .FirstOrDefaultAsync();

                if (tidResult != null)
                {
                    _logger.Information("Producto encontrado asíncronamente en tabla RFID_TID. Identificador: {Identificador}", tidResult.Identificador);
                    return tidResult;
                }

                _logger.Debug("No se encontró resultado en RFID_TID, buscando asíncronamente en RFID_ARTICULO_EPC");

                // Si no hay resultado en TID, buscar en RFID_ARTICULO_EPC
                var epcQuery = _context.RFID_ARTICULO_EPC
                    .Where(a =>
                        (dto.Producto == null || dto.Producto == "" || a.ART_Clave.Contains(dto.Producto)) &&
                        (dto.Identificador == null || dto.Identificador == "" || a.EPC_EPC.Contains(dto.Identificador)) &&
                        (dto.Lote == null || dto.Lote == "" || a.EPC_LOTE.Contains(dto.Lote)) &&
                        (dto.Dato1 == null || dto.Dato1 == "" || a.EPC_Dato1.Contains(dto.Dato1)) &&
                        (dto.Dato2 == null || dto.Dato2 == "" || a.EPC_Dato2.Contains(dto.Dato2))
                    );

                // Filtrar por fecha de caducidad si se proporciona
                if (dto.CAD != null)
                {
                    _logger.Debug("Aplicando filtro de fecha de caducidad: {CAD}", dto.CAD);
                    epcQuery = epcQuery.Where(a => a.EPC_Fec_Caducidad != null);
                }

                var epcResult = epcQuery
                    .AsEnumerable() // Trae los datos a memoria para el filtro de fecha
                    .Where(a =>
                        dto.CAD == null ||
                        (a.EPC_Fec_Caducidad.HasValue &&
                        a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd").Contains(dto.CAD))
                    )
                    .Select(a => new EsperadoCreateDto
                    {
                        Identificador = a.EPC_EPC,
                        CAD = a.EPC_Fec_Caducidad.HasValue ? a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd") : null,
                        Producto = a.ART_Clave,
                        NS = null,
                        Lote = a.EPC_LOTE,
                        Dato1 = a.EPC_Dato1,
                        Dato2 = a.EPC_Dato2
                    })
                    .FirstOrDefault();

                if (epcResult != null)
                {
                    _logger.Information("Producto encontrado asíncronamente en tabla RFID_ARTICULO_EPC. Identificador: {Identificador}, Producto: {Producto}", 
                        epcResult.Identificador, epcResult.Producto);
                    return epcResult;
                }

                _logger.Warning("No se encontró ningún producto con los parámetros proporcionados en búsqueda asíncrona");
                return epcResult;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al buscar producto por parámetros de forma asíncrona. Producto: {Producto}", dto?.Producto);
                throw new Exception($"Error al buscar producto por parámetros: {ex.Message}");
            }
        }

        public async Task<RFID_ARTICULO> GetByIdAsync(string id)
        {
            try
            {
                _logger.Information("Iniciando obtención de producto por ID: {Id}", id);
                
                var producto = _context.RFID_ARTICULO.FirstOrDefault(x => x.ART_Clave == id);
                
                if (producto != null)
                {
                    _logger.Information("Producto encontrado por ID: {Id}, Clave: {Clave}", id, producto.ART_Clave);
                }
                else
                {
                    _logger.Warning("No se encontró producto con ID: {Id}", id);
                }
                
                return producto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener el producto por ID: {Id}", id);
                throw new Exception("Error al obtener el producto por ID: " + ex.Message);
            }
        }

        public async Task<RFID_ARTICULO> GetByClaveAsync(string clave)
        {
            try
            {
                _logger.Information("Iniciando obtención de producto por clave: {Clave}", clave);
                
                var producto = await _context.RFID_ARTICULO
                    .Include(p => p.RFID_ARTICULO_EPC)
                    .Include(p => p.RFID_TID)
                    .FirstOrDefaultAsync(p => p.ART_Clave == clave);
                
                if (producto != null)
                {
                    _logger.Information("Producto encontrado por clave: {Clave}. EPCs: {CantidadEPCs}, TIDs: {CantidadTIDs}", 
                        clave, producto.RFID_ARTICULO_EPC?.Count ?? 0, producto.RFID_TID?.Count ?? 0);
                }
                else
                {
                    _logger.Warning("No se encontró producto con clave: {Clave}", clave);
                }
                
                return producto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener el producto por clave: {Clave}", clave);
                throw new Exception($"Error al obtener el producto por clave: {ex.Message}");
            }
        }
                
        public async Task<RFID_ARTICULO> AddAsync(RFID_ARTICULO producto)
        {
            try
            {
                _logger.Information("Iniciando creación de producto. Clave: {Clave}, Descripción: {Descripcion}", 
                    producto?.ART_Clave, producto?.ART_Descripcion);
                
                _context.RFID_ARTICULO.Add(producto);
                await _context.SaveChangesAsync();
                
                _logger.Information("Producto creado exitosamente. Clave: {Clave}", producto.ART_Clave);
                return producto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el producto. Clave: {Clave}", producto?.ART_Clave);
                throw new Exception("Error al crear el producto: " + ex.Message);
            }
        }

        public async Task<IEnumerable<RFID_ARTICULO>> AddListAsync(IEnumerable<RFID_ARTICULO> productos)
        {
            try
            {
                var cantidad = productos?.Count() ?? 0;
                _logger.Information("Iniciando creación de {Cantidad} productos en lote", cantidad);
                
                _context.RFID_ARTICULO.AddRange(productos);
                await _context.SaveChangesAsync();
                
                _logger.Information("Lote de {Cantidad} productos creado exitosamente", cantidad);
                return productos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el lote de productos. Cantidad: {Cantidad}", productos?.Count() ?? 0);
                throw new Exception("Error al crear los productos: " + ex.Message);
            }
        }

        public async Task UpdateAsync(RFID_ARTICULO producto)
        {
            try
            {
                _logger.Information("Iniciando actualización de producto. Clave: {Clave}", producto?.ART_Clave);
                
                // El producto ya viene modificado por el mapper, solo necesitamos persistir los cambios
                // Entity Framework detectará automáticamente todos los cambios en el producto y sus colecciones
                
                await _context.SaveChangesAsync();
                _logger.Information("Producto actualizado exitosamente. Clave: {Clave}", producto.ART_Clave);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el producto. Clave: {Clave}", producto?.ART_Clave);
                throw new Exception($"Error al actualizar el producto: {ex.Message}");
            }
        }

        public async Task DeleteAsync(string id)
        {
            try
            {
                _logger.Information("Iniciando eliminación de producto. ID: {Id}", id);
                
                var producto = await _context.RFID_ARTICULO
                    .Include(p => p.RFID_ARTICULO_EPC)
                    .Include(p => p.RFID_TID)
                    .FirstOrDefaultAsync(p => p.ART_Clave == id);

                if (producto == null)
                {
                    _logger.Warning("No se encontró el producto con ID {Id} para eliminar", id);
                    throw new Exception($"No se encontró el producto con ID {id}");
                }

                _logger.Debug("Producto encontrado para eliminación. EPCs: {CantidadEPCs}, TIDs: {CantidadTIDs}", 
                    producto.RFID_ARTICULO_EPC?.Count ?? 0, producto.RFID_TID?.Count ?? 0);

                // Eliminar los registros relacionados primero
                if (producto.RFID_ARTICULO_EPC != null)
                {
                    _logger.Debug("Eliminando {Cantidad} EPCs relacionados", producto.RFID_ARTICULO_EPC.Count);
                    _context.RFID_ARTICULO_EPC.RemoveRange(producto.RFID_ARTICULO_EPC);
                }

                if (producto.RFID_TID != null)
                {
                    _logger.Debug("Eliminando {Cantidad} TIDs relacionados", producto.RFID_TID.Count);
                    _context.RFID_TID.RemoveRange(producto.RFID_TID);
                }

                // Finalmente eliminar el producto
                _context.RFID_ARTICULO.Remove(producto);
                await _context.SaveChangesAsync();
                
                _logger.Information("Producto y sus relaciones eliminados exitosamente. ID: {Id}", id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al eliminar el producto y sus relaciones. ID: {Id}", id);
                throw new Exception($"Error al eliminar el producto y sus relaciones: {ex.Message}");
            }
        }

        //insertar informacion en tabla RFID_ARTICULO_EPC
        public async Task<IEnumerable<RFID_ARTICULO_EPC>> AddOrdenamientoEPC(IEnumerable<RFID_ARTICULO_EPC> dto)
        {
            try
            {
                var cantidad = dto?.Count() ?? 0;
                _logger.Information("Iniciando inserción de {Cantidad} ordenamientos EPC", cantidad);
                
                _context.RFID_ARTICULO_EPC.AddRange(dto);
                await _context.SaveChangesAsync();
                
                _logger.Information("{Cantidad} ordenamientos EPC insertados exitosamente", cantidad);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al agregar ordenamiento EPC. Cantidad: {Cantidad}", dto?.Count() ?? 0);
                throw new Exception("Error al agregar ordenamiento EPC: " + ex.Message);
            }
        }

        public async Task<IEnumerable<RFID_TID>> AddOrdenamientoTID(IEnumerable<RFID_TID> dto)
        {
            try
            {
                var cantidad = dto?.Count() ?? 0;
                _logger.Information("Iniciando inserción de {Cantidad} ordenamientos TID", cantidad);
                
                _context.RFID_TID.AddRange(dto);
                await _context.SaveChangesAsync();
                
                _logger.Information("{Cantidad} ordenamientos TID insertados exitosamente", cantidad);
                return dto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al agregar ordenamiento TID. Cantidad: {Cantidad}", dto?.Count() ?? 0);
                throw new Exception("Error al agregar ordenamiento TID: " + ex.Message);
            }
        }

        //verificasion de existencia del identificador
        public async Task<bool> ExisteIdentificadorEnEPC(string identificador)
        {
            try
            {
                _logger.Debug("Verificando existencia de identificador en EPC: {Identificador}", identificador);
                
                var existe = await _context.RFID_ARTICULO_EPC.AnyAsync(e => e.EPC_EPC == identificador);
                
                _logger.Debug("Resultado de verificación EPC para identificador {Identificador}: {Existe}", identificador, existe);
                
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar existencia de identificador en EPC: {Identificador}", identificador);
                throw;
            }
        }

        public async Task<bool> ExisteIdentificadorEnTID(string identificador)
        {
            try
            {
                _logger.Debug("Verificando existencia de identificador en TID: {Identificador}", identificador);
                
                var existe = await _context.RFID_TID.AnyAsync(t => t.TID_Clave == identificador);
                
                _logger.Debug("Resultado de verificación TID para identificador {Identificador}: {Existe}", identificador, existe);
                
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar existencia de identificador en TID: {Identificador}", identificador);
                throw;
            }
        }

        public async Task<bool> ExisteClaveProductoAsync(string clave)
        {
            try
            {
                _logger.Debug("Verificando existencia de clave de producto: {Clave}", clave);
                
                var existe = await _context.RFID_ARTICULO.AnyAsync(p => p.ART_Clave == clave);
                
                _logger.Debug("Resultado de verificación de clave de producto {Clave}: {Existe}", clave, existe);
                
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar si existe la clave del producto: {Clave}", clave);
                throw new Exception($"Error al verificar si existe la clave del producto: {ex.Message}");
            }
        }

        public async Task<string> ObtenerTipoOrdenamientoPorClaveAsync(string clave)
        {
            try
            {
                _logger.Information("Obteniendo tipo de ordenamiento para producto con clave: {Clave}", clave);
                
                var producto = await _context.RFID_ARTICULO
                    .Include(p => p.RFID_TIPO_ORDENAMIENTO)
                    .FirstOrDefaultAsync(p => p.ART_Clave == clave);

                var tipoOrdenamiento = producto?.TOR_Clave;
                
                if (tipoOrdenamiento != null)
                {
                    _logger.Information("Tipo de ordenamiento obtenido para producto {Clave}: {TipoOrdenamiento}", clave, tipoOrdenamiento);
                }
                else
                {
                    _logger.Warning("No se encontró tipo de ordenamiento para producto con clave: {Clave}", clave);
                }
                
                return tipoOrdenamiento;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener el tipo de ordenamiento por clave: {Clave}", clave);
                throw new Exception($"Error al obtener el tipo de ordenamiento por clave: {ex.Message}");
            }
        }

        public async Task<bool> ExisteIdentificadorEnEPCPorProducto(string identificador, string productoClave)
        {
            try
            {
                _logger.Debug("Verificando existencia de identificador en EPC para producto: {Identificador}, Producto: {ProductoClave}", identificador, productoClave);
                
                var existe = await _context.RFID_ARTICULO_EPC.AnyAsync(e => e.EPC_EPC == identificador && e.ART_Clave == productoClave);
                
                _logger.Debug("Resultado de verificación EPC por producto para identificador {Identificador}: {Existe}", identificador, existe);
                
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar existencia de identificador en EPC por producto: {Identificador}, Producto: {ProductoClave}", identificador, productoClave);
                throw;
            }
        }

        public async Task<bool> ExisteIdentificadorEnTIDPorProducto(string identificador, string productoClave)
        {
            try
            {
                _logger.Debug("Verificando existencia de identificador en TID para producto: {Identificador}, Producto: {ProductoClave}", identificador, productoClave);
                
                var existe = await _context.RFID_TID.AnyAsync(t => t.TID_Clave == identificador && t.TID_Asignado == productoClave);
                
                _logger.Debug("Resultado de verificación TID por producto para identificador {Identificador}: {Existe}", identificador, existe);
                
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar existencia de identificador en TID por producto: {Identificador}, Producto: {ProductoClave}", identificador, productoClave);
                throw;
            }
        }
    }
}