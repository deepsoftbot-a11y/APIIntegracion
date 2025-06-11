using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.Productos.Interfaces
{
    public interface IProductoRepository
    {
        Task<IEnumerable<RFID_ARTICULO>> GetAllAsync();
        //agregar metod para consultar informacion del producto
        EsperadoCreateDto FindByParam(EsperadoCreateDto dto);
        Task<RFID_ARTICULO> GetByIdAsync(string id);
        Task<RFID_ARTICULO> AddAsync(RFID_ARTICULO producto);
        Task<IEnumerable<RFID_ARTICULO>> AddListAsync(IEnumerable<RFID_ARTICULO> productos);
        Task UpdateAsync(RFID_ARTICULO producto);
        Task DeleteAsync(string id);
        Task<IEnumerable<RFID_ARTICULO_EPC>> AddOrdenamientoEPC(IEnumerable<RFID_ARTICULO_EPC> dto);
        Task<IEnumerable<RFID_TID>> AddOrdenamientoTID(IEnumerable<RFID_TID> dto);
        Task<bool> ExisteIdentificadorEnEPC(string identificador);
        Task<bool> ExisteIdentificadorEnTID(string identificador);
    }
} 