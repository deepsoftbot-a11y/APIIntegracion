using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Productos.DTOs
{
    /// <summary>
    /// DTO para actualización de productos existentes
    /// </summary>
    public class ProductoUpdateDto
    {
        /// <summary>
        /// Clave única que identifica al producto a actualizar.
        /// Esta clave debe existir en la base de datos.
        /// </summary>
        public string Clave { get; set; }

        /// <summary>
        /// Descripción detallada del producto.
        /// </summary>
        public string Descripcion { get; set; }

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