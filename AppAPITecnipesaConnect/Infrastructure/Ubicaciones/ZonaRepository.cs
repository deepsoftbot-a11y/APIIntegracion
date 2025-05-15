using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Infrastructure.Ubicaciones
{
    public class ZonaRepository : ITRepository<RFID_ZONA>
    {
        private readonly BD_TCEntities _context;
        public ZonaRepository(BD_TCEntities context)
        {
            _context = context;
        }

        public bool Create(RFID_ZONA entity)
        {
            throw new NotImplementedException();
        }

        public bool CreateList(List<RFID_ZONA> entity)
        {
            throw new NotImplementedException();
        }

        public void Delete(string id)
        {
            throw new NotImplementedException();
        }

        public List<RFID_ZONA> GetAll()
        {
            try
            {
                return _context.RFID_ZONA.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener las zonas: " + ex.Message);
            }
        }

        public RFID_ZONA GetById(string id)
        {
            throw new NotImplementedException();
        }

        public void Update(RFID_ZONA entity)
        {
            throw new NotImplementedException();
        }
    }
}