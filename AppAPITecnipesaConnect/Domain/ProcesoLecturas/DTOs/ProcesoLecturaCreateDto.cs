namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class ProcesoLecturaCreateDto
    {
        public string ID_Lectura { get; set; }
        public string Campo_Libre { get; set; }
        public string Instalacion { get; set; }
        public string Almacen { get; set; }
        public string Zona { get; set; }       
        public int Tipo_Proceso { get; set; }
        public bool Sentido { get; set; }
        public bool Catalogo { get; set; }
        public int Estatus { get; set; }
        public bool Validador { get; set; }
        public bool Control_Baliza { get; set; }
        
    }
} 