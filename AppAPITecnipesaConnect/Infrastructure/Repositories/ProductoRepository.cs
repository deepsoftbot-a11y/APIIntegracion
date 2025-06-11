using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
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

        public ProductoRepository(BD_TCEntities context)
        {
            _context = context;
        }

        public async Task<IEnumerable<RFID_ARTICULO>> GetAllAsync()
        {
            try
            {
                return await _context.RFID_ARTICULO.ToListAsync();
            }
            catch (Exception ex)
            {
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
            // Validar que Clave sea obligatorio
            if (string.IsNullOrWhiteSpace(dto.Producto))
                throw new Exception("El parámetro Clave es obligatorio.");

            // Buscar primero en RFID_TID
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
                return tidResult;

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
                return epcResult;
            return null;
        }

        public async Task<RFID_ARTICULO> GetByIdAsync(string id)
        {
            try
            {
                return _context.RFID_ARTICULO.FirstOrDefault(x => x.ART_Clave == id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el producto por ID: " + ex.Message);
            }
        }
                
        public async Task<RFID_ARTICULO> AddAsync(RFID_ARTICULO producto)
        {
            try
            {
                _context.RFID_ARTICULO.Add(producto);
                await _context.SaveChangesAsync();
                return producto;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear el producto: " + ex.Message);
            }
        }

        public async Task<IEnumerable<RFID_ARTICULO>> AddListAsync(IEnumerable<RFID_ARTICULO> productos)
        {
            try
            {
                _context.RFID_ARTICULO.AddRange(productos);
                await _context.SaveChangesAsync();
                return productos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear los productos: " + ex.Message);
            }
        }

        public async Task UpdateAsync(RFID_ARTICULO producto)
        {
            try
            {
                var existingProduct = await _context.RFID_ARTICULO.FindAsync(producto.ART_Clave);
                if (existingProduct == null)
                {
                    throw new Exception($"No se encontró el producto con clave {producto.ART_Clave}");
                }

                _context.Entry(existingProduct).CurrentValues.SetValues(producto);
                
                // Actualizar las colecciones relacionadas
                if (producto.RFID_ARTICULO_EPC != null)
                {
                    existingProduct.RFID_ARTICULO_EPC.Clear();
                    foreach (var epc in producto.RFID_ARTICULO_EPC)
                    {
                        epc.ART_Clave = producto.ART_Clave;
                        existingProduct.RFID_ARTICULO_EPC.Add(epc);
                    }
                }

                if (producto.RFID_TID != null)
                {
                    existingProduct.RFID_TID.Clear();
                    foreach (var tid in producto.RFID_TID)
                    {                       
                        existingProduct.RFID_TID.Add(tid);
                    }
                }

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al actualizar el producto: {ex.Message}");
            }
        }

        public async Task DeleteAsync(string id)
        {
            try
            {
                var producto = await _context.RFID_ARTICULO
                    .Include(p => p.RFID_ARTICULO_EPC)
                    .Include(p => p.RFID_TID)
                    .FirstOrDefaultAsync(p => p.ART_Clave == id);

                if (producto == null)
                {
                    throw new Exception($"No se encontró el producto con ID {id}");
                }

                // Eliminar los registros relacionados primero
                if (producto.RFID_ARTICULO_EPC != null)
                {
                    _context.RFID_ARTICULO_EPC.RemoveRange(producto.RFID_ARTICULO_EPC);
                }

                if (producto.RFID_TID != null)
                {
                    _context.RFID_TID.RemoveRange(producto.RFID_TID);
                }

                // Finalmente eliminar el producto
                _context.RFID_ARTICULO.Remove(producto);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al eliminar el producto y sus relaciones: {ex.Message}");
            }
        }

        //insertar informacion en tabla RFID_ARTICULO_EPC y RFID_TID
        public async Task<IEnumerable<RFID_ARTICULO_EPC>> AddOrdenamientoEPC(IEnumerable<RFID_ARTICULO_EPC> dto)
        {
            try
            {
                var nuevos = new List<RFID_ARTICULO_EPC>();
                foreach (var item in dto)
                {
                    // Verifica si ya existe un registro con la misma clave única (EPC_EPC)
                    bool existe = _context.RFID_ARTICULO_EPC.Any(e => e.EPC_EPC == item.EPC_EPC);
                    if (!existe)
                    {
                        nuevos.Add(item);
                    }
                }
                if (nuevos.Any())
                {
                    _context.RFID_ARTICULO_EPC.AddRange(nuevos);
                    await _context.SaveChangesAsync();
                }
                return nuevos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar ordenamiento: " + ex.Message);
            }
        }

        public async Task<IEnumerable<RFID_TID>> AddOrdenamientoTID(IEnumerable<RFID_TID> dto)
        {
            try
            {
                var nuevos = new List<RFID_TID>();
                foreach (var item in dto)
                {
                    // Verifica si ya existe un registro con la misma clave única (TID_Clave)
                    bool existe = _context.RFID_TID.Any(t => t.TID_Clave == item.TID_Clave);
                    if (!existe)
                    {
                        nuevos.Add(item);
                    }
                }
                if (nuevos.Any())
                {
                    _context.RFID_TID.AddRange(nuevos);
                    await _context.SaveChangesAsync();
                }
                return nuevos;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar ordenamiento: " + ex.Message);
            }
        }

        //verificasion de existencia del identificador
        public async Task<bool> ExisteIdentificadorEnEPC(string identificador)
        {
            // Usa tu contexto de base de datos real aquí
            return await _context.RFID_ARTICULO_EPC.AnyAsync(e => e.EPC_EPC == identificador);
        }

        public async Task<bool> ExisteIdentificadorEnTID(string identificador)
        {
            // Usa tu contexto de base de datos real aquí
            return await _context.RFID_TID.AnyAsync(t => t.TID_Clave == identificador);
        }
    }
}