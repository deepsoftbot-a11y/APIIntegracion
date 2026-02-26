using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class ReporteTagsDto
    {
        public string ID_Lectura { get; set; }
        public string Instalacion { get; set; }
        public string Almacen { get; set; }
        public string Zona { get; set; }
        public string Reader_name { get; set; }
        public string Mac_address { get; set; }
        public List<TagEnv> Tag_Reads { get; set; }
    }

    public class TagEnv
    {
        public string Tid { get; set; }
        public string Epc { get; set; }
        public string Rssi { get; set; }
        public int Puerto { get; set; }
        public string Now { get; set; }
        public int? FirstSeenSector { get; set; }
        public int? LastSeenSector { get; set; }
    }
}