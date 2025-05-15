using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Usuarios.Models
{
    public class Usuarios_mdl
    {
        public string USU_UsuarioID { get; set; }
        public string USU_NombreUsuario { get; set; }
        public string USU_ContraseñaHash { get; set; }
        public bool USU_Activo { get; set; }
        public int ROL_RolID { get; set; }
        public string ROL_NombreRol { get; set; }

    }
}