using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;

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