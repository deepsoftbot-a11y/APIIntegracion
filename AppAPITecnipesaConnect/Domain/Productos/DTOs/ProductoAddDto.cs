using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Productos.DTOs
{
    public class ProductoAddDto
    {
        public string Clave { get; set; }
        public string Descripcion { get; set; }
        public string Tipo_Ordenamiento { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public List<OrdenamientoDto> Ordenamientos { get; set; }
    }
}