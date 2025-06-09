using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class ProcesoLecturaPorIdUbicacionDto
    {
        public string ID_Lectura { get; set; }
        public string CampoLibre { get; set; }
        public string TipoProceso { get; set; }
        public string Estatus { get; set; }
        public string FechaInicio { get; set; }
        public string FechaModificacion { get; set; }
        public string Instalacion { get; set; }
        public string Almacen { get; set; }
        public string Zona { get; set; }

    }
}