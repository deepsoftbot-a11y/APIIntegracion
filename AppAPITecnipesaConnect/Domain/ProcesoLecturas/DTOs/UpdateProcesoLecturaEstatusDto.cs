using System.ComponentModel.DataAnnotations;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class UpdateProcesoLecturaEstatusDto
    {
        public string ID_Lectura { get; set; }
        public string Instalacion { get; set; }
        public string Almacen { get; set; }
        public string Zona { get; set; }
        public int? Estado_Lectura { get; set; }
        public int? Avisador_Acustico { get; set; }
        public int? Ambar { get; set; }
        public int? Rojo { get; set; }
        public int? Verde { get; set; }
        public int? Azul { get; set; }
    }
} 