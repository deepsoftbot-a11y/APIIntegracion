using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class Esperados_mdl
    {
        public int ESP_Id { get; set; }
        [Required(ErrorMessage = "El campo Folio es requerido")]
        public string FOL_Folio { get; set; }
        [Required(ErrorMessage = "El campo Producto Clave es requerido")]
        public string ESP_Producto { get; set; }
        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public int ESP_Cantidad { get; set; }
        public string ESP_NS { get; set; }
        public string ESP_LO { get; set; }
        public string ESP_FC { get; set; }
        public string ESP_IDE { get; set; }
        public string ESP_Dato1 { get; set; }
        public string ESP_Dato2 { get; set; }
    }
}