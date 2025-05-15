using MediatR;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Queries
{
    public class GetProcesoLecturaByIdQuery : IRequest<ProcesoLecturaDto>
    {
        public string IdLectura { get; }

        public GetProcesoLecturaByIdQuery(string idLectura)
        {
            IdLectura = idLectura;
        }
    }
} 