using System;

namespace AppAPITecnipesaConnect.Domain.Productos.Entities
{
    public class Producto
    {
        public string ART_Clave { get; set; }
        public string ART_Descripcion { get; set; }
        public string TOR_Clave { get; set; }
        public string ART_Dato1 { get; set; }
        public string ART_Dato2 { get; set; }
        public string EPC_LOTE { get; set; }
        public string EPC_Fec_Caducidad { get; set; }
        public string EPC_EPC { get; set; }
        public string EPC_Dato1 { get; set; }
        public string EPC_Dato2 { get; set; }
        public string TID_NumSerie { get; set; }
        public string TID_Clave { get; set; }
        public string TID_Dato1 { get; set; }
        public string TID_Dato2 { get; set; }
    }
} 