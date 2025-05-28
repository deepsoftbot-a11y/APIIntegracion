using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.Mapa.Interfaces
{
    public interface IMapaRepository
    {
        List<RFID_MAPA> getByUbicacion(string insClave, string almClave, string zonaClave);
    }
}
