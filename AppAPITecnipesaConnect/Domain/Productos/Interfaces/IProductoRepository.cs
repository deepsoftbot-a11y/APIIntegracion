using System.Collections.Generic;
using System.Threading.Tasks;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;

namespace AppAPITecnipesaConnect.Domain.Productos.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<RFID_ARTICULO>> GetAllAsync();
        Task<RFID_ARTICULO> GetByIdAsync(string id);
        Task<RFID_ARTICULO> AddAsync(RFID_ARTICULO producto);
        Task<IEnumerable<RFID_ARTICULO>> AddListAsync(IEnumerable<RFID_ARTICULO> productos);
        Task UpdateAsync(RFID_ARTICULO producto);
        Task DeleteAsync(string id);
    }
} 