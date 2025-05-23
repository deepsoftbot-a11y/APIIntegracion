using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class ControlBalizaDto
    {
        public int? Avisador_Acustico { get; set; }
        public int? Ambar { get; set; }
        public int? Rojo { get; set; }
        public int? Verde { get; set; }
        public int? Azul { get; set; }
    }
}