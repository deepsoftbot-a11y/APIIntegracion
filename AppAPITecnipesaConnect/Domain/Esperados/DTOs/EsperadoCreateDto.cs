using System;

namespace AppAPITecnipesaConnect.Domain.Esperados.DTOs
{
    public class EsperadoCreateDto
    {
        public string IDLectura { get; set; }
        public int Cantidad { get; set; }
        public string Clave { get; set; }
        public string Identificador { get; set; }
        public string Lote{ get; set; }
        public string Caducidad { get; set; }
        public string Numero_Serie { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
    }
} 