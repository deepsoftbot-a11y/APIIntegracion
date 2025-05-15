using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class ProcesosLecturas_mdl
    {
        [Required(ErrorMessage = "El campo Folio es requerido")]
        public string FOL_Folio { get; set; }
        public string FOL_CampoLibre { get; set; }
        [Required(ErrorMessage = "El campo Tipo de Proceso es requerido")]
        public int FOL_TipoProceso { get; set; }
        public bool FOL_Sentido { get; set; }
        public bool FOL_ControlBaliza { get; set; }
        public bool FOL_Match { get; set; }
        public bool FOL_Trazabilidad { get; set; }
        public bool FOL_Validador { get; set; }
        public bool FOL_FiltroPallet { get; set; }
        public int FOL_Estatus { get; set; }
        [Required(ErrorMessage = "El campo Instalación es requerido")]
        public string INS_Clave { get; set; }
        [Required(ErrorMessage = "El campo Almacén es requerido")]
        public string ALM_Clave { get; set; }
        [Required(ErrorMessage = "El campo Zona es requerido")]
        public string ZON_Clave { get; set; }
        [Required(ErrorMessage = "El campo Usuario Inicio es requerido")]
        public string USU_Clave_Inicio { get; set; }
        public string USU_Clave_Fin { get; set; }
        [Required(ErrorMessage = "El campo Fecha Inicio es requerido")]
        public System.DateTime FOL_FechaInicio { get; set; }
        public Nullable<System.DateTime> FOL_FechaFin { get; set; }
    }
}