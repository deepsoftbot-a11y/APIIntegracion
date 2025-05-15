using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.Esperados.Interfaces
{
    public interface IEsperadosRepository
    {
        Task<List<RFID_ESPERADO>> GetAllAsync();
        Task<RFID_ESPERADO> GetByIdAsync(int id);
        Task<List<RFID_ESPERADO>> GetByFolioAsync(string folio);
        Task<RFID_ESPERADO> CreateAsync(RFID_ESPERADO esperado);
        Task<List<RFID_ESPERADO>> CreateEsperados(List<RFID_ESPERADO> esperados);
        Task<RFID_ESPERADO> UpdateAsync(RFID_ESPERADO esperado);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
} 