using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class ResultDto
    {
        public bool Success { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();
        public string Message { get; set; }
    }
} 