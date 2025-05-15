using MediatR;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands
{
    public class CreateProcesoLecturaCommand : IRequest<ResultDto>
    {
        public ProcesoLecturaCreateDto Dto { get; set; }

        public CreateProcesoLecturaCommand(ProcesoLecturaCreateDto dto)
        {
            Dto = dto;
        }
    }
} 