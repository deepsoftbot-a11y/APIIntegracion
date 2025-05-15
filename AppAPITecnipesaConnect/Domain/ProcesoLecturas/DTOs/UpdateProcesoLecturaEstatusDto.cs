using System.ComponentModel.DataAnnotations;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class UpdateProcesoLecturaEstatusDto
    {
        [Required(ErrorMessage = "El ID de lectura es requerido")]
        public string IdLectura { get; set; }

        [Required(ErrorMessage = "El estatus es requerido")]
        [Range(1, 2, ErrorMessage = "El estatus debe ser 1 o 2")]
        public int Estatus { get; set; }
    }
} 