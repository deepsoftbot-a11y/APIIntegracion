using System;

namespace AppAPITecnipesaConnect.Domain.Esperados.DTOs
{
    public class EsperadoCreateDto
    {
        public string ID_Lectura { get; set; }
        public int Cantidad { get; set; }
        public string Producto { get; set; }
        public string Identificador { get; set; }
        public string Lote{ get; set; }
        public string CAD { get; set; }
        public string NS { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
    }
} 