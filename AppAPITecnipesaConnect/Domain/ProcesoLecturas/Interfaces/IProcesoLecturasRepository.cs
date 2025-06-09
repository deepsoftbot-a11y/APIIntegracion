using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces
{
    public interface IProcesoLecturasRepository
    {
        List<RFID_FOLIO_LECTURAS> ReadByUbicacion(Ubicaciones_mdl ubicacion);
        List<RFID_FOLIO_LECTURAS> ReadByUbicacionActivos(Ubicaciones_mdl ubicacion);
        //Retorna el proceso de lectura y validacion
        RFID_FOLIO_LECTURAS ReadByidLectura(string idLectura);
        List<RFID_LECTURAS_AG> ReadLecturasByDireccion(string idLectura, string direccion);
        bool CreateProcesoLectura(RFID_FOLIO_LECTURAS lectura);
        bool CreateEsperados(List<RFID_ESPERADO> esperados);
        bool Update(RFID_FOLIO_LECTURAS lectura);
        ProcesoLecturaPorIdUbicacionDto GetByIdOrUbicacion(string ID_Lectura, string Instalacion, string Almacen, string Zona, out ResultDto resultDto);
    }
}
