using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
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

        //agregar metodo para consultar informacion del producto

        public EsperadoCreateDto FindByParam(EsperadoCreateDto dto)
        {
            // Validar que Clave sea obligatorio
            if (string.IsNullOrWhiteSpace(dto.Producto))
                throw new Exception("El parámetro Clave es obligatorio.");

            // Buscar primero en RFID_TID
            var tidResult = _context.RFID_TID
                .Where(t =>
                    (dto.Lote == null || t.TID_Asignado.Contains(dto.Lote)) &&
                    (dto.Identificador == null || t.TID_Clave.Contains(dto.Identificador)) &&
                    (dto.NS == null || t.TID_NumSerie.Contains(dto.NS)) &&
                    (dto.Dato1 == null || t.TID_Dato1.Contains(dto.Dato1)) &&
                    (dto.Dato2 == null || t.TID_Dato2.Contains(dto.Dato2))
                )
                .Select(t => new EsperadoCreateDto
                {
                    Identificador = t.TID_Clave,
                    NS = t.TID_NumSerie,
                    Dato1 = t.TID_Dato1,
                    Dato2 = t.TID_Dato2
                })
                .FirstOrDefault();

            if (tidResult != null)
                return tidResult;

            // Si no hay resultado en TID, buscar en RFID_ARTICULO_EPC
            var epcResult = _context.RFID_ARTICULO_EPC
                .Where(a =>
                    (dto.Lote == null || a.ART_Clave.Contains(dto.Lote)) &&
                    (dto.Identificador == null || a.EPC_EPC.Contains(dto.Identificador)) &&
                    (dto.Lote == null || a.EPC_LOTE.Contains(dto.Lote)) &&
                    (dto.CAD == null || (a.EPC_Fec_Caducidad != null && a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd").Contains(dto.CAD))) &&
                    (dto.Dato1 == null || a.EPC_Dato1.Contains(dto.Dato1)) &&
                    (dto.Dato2 == null || a.EPC_Dato2.Contains(dto.Dato2))
                )
                .Select(a => new EsperadoCreateDto
                {
                    Identificador = a.EPC_EPC,
                    CAD = a.EPC_Fec_Caducidad.HasValue ? a.EPC_Fec_Caducidad.Value.ToString("yyyy-MM-dd") : null,
                    Lote = a.EPC_LOTE,
                    Dato1 = a.EPC_Dato1,
                    Dato2 = a.EPC_Dato2
                })
                .FirstOrDefault();

            return epcResult;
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
    }
}