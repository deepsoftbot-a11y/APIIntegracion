using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class ReporteProductoDto
    {
        public string ID_Lectura { get; set; }
        public string Instalacion { get; set; }
        public string Almacen { get; set; }
        public string Zona { get; set; }
        public string Fecha_Registro { get; set; }
        public List<productoEnv> Lista { get; set; }
    }

    public class productoEnv
    {
        public decimal Cantidad { get; set; }
        public string Producto { get; set; }
        public string Descripcion { get; set; }
        public string Lote { get; set; }
        public string CAD { get; set; }
        public string NS { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public int Tipo_Proceso { get; set; }
        public bool Validacion { get; set; }
    }
}