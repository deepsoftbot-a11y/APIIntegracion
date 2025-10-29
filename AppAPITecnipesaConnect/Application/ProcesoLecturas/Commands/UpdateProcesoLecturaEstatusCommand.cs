using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using MediatR;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands
{
    public class UpdateProcesoLecturaEstatusCommand : IRequest<ResultDto>
    {
        public UpdateProcesoLecturaEstatusDto Dto { get; }

        public UpdateProcesoLecturaEstatusCommand(UpdateProcesoLecturaEstatusDto dto)
        {
            Dto = dto;
        }
    }
}