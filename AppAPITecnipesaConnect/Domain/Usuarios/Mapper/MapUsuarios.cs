using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Domain.Usuarios.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Usuarios.Mapper
{
    public class MapUsuarios
    {
        public List<Usuarios_mdl> CombinarLista(List<SEG_USUARIOS> lista)
        {
            ExpressMapper.Mapper.Reset();
            ExpressMapper.Mapper.Register<SEG_USUARIOS, Usuarios_mdl>()
                .Member(dest => dest.ROL_RolID, src => src.SEG_ROLES.First().ROL_RolID)
                .Member(dest => dest.ROL_NombreRol, src => src.SEG_ROLES.First().ROL_NombreRol);
            // Mapear lista
            return ExpressMapper.Mapper.Map<List<SEG_USUARIOS>, List<Usuarios_mdl>>(lista);
        }
    }
}