using AppAPITecnipesaConnect.Domain.Lector.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Linq;

namespace AppAPITecnipesaConnect.Infrastructure.Repositories
{
    public class LectorRepository : ILectorRepository
    {
        private readonly BD_TCEntities _context;

        public LectorRepository(BD_TCEntities context)
        {
            _context = context;
        }

        public RFID_LECTOR GetByHostName(string hostName)
        {
            try
            {
                return _context.RFID_LECTOR.FirstOrDefault(l => l.LEC_HostName == hostName);
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener lector por HostName: " + ex.Message);
            }
        }
    }
}
