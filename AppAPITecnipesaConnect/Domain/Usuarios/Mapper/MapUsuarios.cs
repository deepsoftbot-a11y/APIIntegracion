using AppAPITecnipesaConnect.Domain.Usuarios.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Domain.Usuarios.Mapper
{
    public class MapUsuarios
    {
        public MapUsuarios()
        {
            ExpressMapper.Mapper.Register<SEG_USUARIOS, Usuarios_mdl>()
                .Member(dest => dest.ROL_RolID, src => src.SEG_ROLES.FirstOrDefault() != null ? src.SEG_ROLES.FirstOrDefault().ROL_RolID : 0)
                .Member(dest => dest.ROL_NombreRol, src => src.SEG_ROLES.FirstOrDefault() != null ? src.SEG_ROLES.FirstOrDefault().ROL_NombreRol : null);
        }

        public List<Usuarios_mdl> CombinarLista(List<SEG_USUARIOS> lista)
        {
            return ExpressMapper.Mapper.Map<List<SEG_USUARIOS>, List<Usuarios_mdl>>(lista);
        }
    }
}