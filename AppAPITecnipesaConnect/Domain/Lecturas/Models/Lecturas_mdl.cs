using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class Lecturas_mdl
    {
        public ProcesosLecturas_mdl Proceso { get; set; }
        public List<Esperados_mdl> Esperados { get; set; }
        public List<LecturasCatalogo_mdl> LecturasCatalogo { get; set; }
        public List<LecturasTag_mdl> LecturasTag { get; set; }
    }
}