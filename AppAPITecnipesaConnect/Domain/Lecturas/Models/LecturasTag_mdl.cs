using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class LecturasTag_mdl
    {
        [Required(ErrorMessage = "El campo idlectura es requerido")]
        public string idlectura { get; set; }
        [Required(ErrorMessage = "El campo tid es requerido")]
        public string tid { get; set; }
        [Required(ErrorMessage = "El campo epc es requerido")]
        public string epc { get; set; }
        public string rssi { get; set; }
        [Required(ErrorMessage = "El campo timestamp es requerido")]
        public string timestamp { get; set; }
        [Required(ErrorMessage = "El campo macaddress es requerido")]
        public string macaddress { get; set; }
        public int port { get; set; }
        [Required(ErrorMessage = "El campo idlectura es requerido")]
        public int count { get; set; }
    }
}