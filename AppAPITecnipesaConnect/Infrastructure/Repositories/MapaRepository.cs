using AppAPITecnipesaConnect.Domain.Mapa.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Infrastructure.Repositories
{
    public class MapaRepository : IMapaRepository
    {
        private readonly BD_TCEntities _context;
        public MapaRepository(BD_TCEntities context)
        {
            _context = context;
        }
        public List<RFID_MAPA> getByUbicacion(string insClave, string almClave, string zonaClave)
        {
            try
            {
                return _context.RFID_MAPA
                    .Where(m => m.INS_Clave == insClave && m.ALM_Clave == almClave && m.ZON_Clave == zonaClave)
                    .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener el mapa por ubicación: " + ex.Message);
            }
        }
    }
}