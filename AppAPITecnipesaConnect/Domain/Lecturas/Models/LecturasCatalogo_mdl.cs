using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class LecturasCatalogo_mdl
    {
        public int LAG_ID { get; set; }
        [Required(ErrorMessage = "El campo Producto Clave es requerido")]
        public string LAG_articuloclave { get; set; }
        public string LAG_descripcion { get; set; }
        [Required(ErrorMessage = "El campo Cantidad es requerido")]
        public int LAG_cantidad { get; set; }
        [Required(ErrorMessage = "El campo Fecha Registro es requerido")]
        public string LAG_fechar { get; set; }
        public string LAG_ns { get; set; }
        public string LAG_lote { get; set; }
        public string LAG_fechacaducidad { get; set; }
        [Required(ErrorMessage = "El campo E/S es requerido")]
        public string LAG_es { get; set; }
        [Required(ErrorMessage = "El campo Instalación es requerido")]
        public string LAG_instalacion { get; set; }
        [Required(ErrorMessage = "El campo Almacén es requerido")]
        public string LAG_almacen { get; set; }
        [Required(ErrorMessage = "El campo Ubicación es requerido")]
        public string LAG_zona { get; set; }
        [Required(ErrorMessage = "El campo Identificador es requerido")]
        public string LAG_identificador { get; set; }
        public string LAG_MacAddress { get; set; }
        public string LAG_combinado { get; set; }
        public string LAG_usuario { get; set; }
        [Required(ErrorMessage = "El campo Folio es requerido")]
        public string LAG_Folio { get; set; }
        public string LAG_Dato1 { get; set; }
        public string LAG_Dato2 { get; set; }
        public string LAG_Dato3 { get; set; }
        public string LAG_Dato4 { get; set; }
        //[Required(ErrorMessage = "El campo EPC es requerido")]
        public string LAG_epc { get; set; }
    }
}