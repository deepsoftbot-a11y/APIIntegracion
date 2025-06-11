using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Productos.DTOs
{
    public class AgregarOrdenamientoDto
    {
        public string Clave { get; set; }
        public string Identificador { get; set; }
        //public string Tipo_Ordenamiento { get; set; } 
        public string Lote { get; set; }
        public string Caducidad { get; set; }
        public string Numero_Serie { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
    }
}