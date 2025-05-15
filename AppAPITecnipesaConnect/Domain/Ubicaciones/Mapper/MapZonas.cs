
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.Ubicaciones.Mapper
{
    public class MapZonas
    {
        public List<Ubicaciones_mdl> CombinarLista(List<RFID_ZONA> lista)
        {
            ExpressMapper.Mapper.Reset();
            ExpressMapper.Mapper.Register<RFID_ZONA, Ubicaciones_mdl>()
                .Member(dest => dest.Instalacion, src => src.INS_Clave)
                .Member(dest => dest.Almacen, src => src.ALM_Clave)
                .Member(dest => dest.Zona, src => src.ZON_Clave);
            // Mapear lista
            return ExpressMapper.Mapper.Map<List<RFID_ZONA>, List<Ubicaciones_mdl>>(lista);
        }
    }
}