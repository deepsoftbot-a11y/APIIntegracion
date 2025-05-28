using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Productos.DTOs
{
    public class ProductoAddDto
    {
        /// <summary>
        /// Clave única que identifica al producto.
        /// </summary>
        public string Clave { get; set; }

        /// <summary>
        /// Descripción detallada del producto.
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Tipo de ordenamiento o identificador del producto (por ejemplo: EPC, TID, etc.).
        /// </summary>
        public string Tipo_Ordenamiento { get; set; }

        /// <summary>
        /// Dato adicional 1 relacionado con el producto.
        /// </summary>
        public string Dato1 { get; set; }

        /// <summary>
        /// Dato adicional 2 relacionado con el producto.
        /// </summary>
        public string Dato2 { get; set; }

        /// <summary>
        /// Lista de ordenamientos asociados al producto (por ejemplo, lotes, identificadores, etc.).
        /// </summary>
        public List<OrdenamientoDto> Ordenamientos { get; set; }
    }
}