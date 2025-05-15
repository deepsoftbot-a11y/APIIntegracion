using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Esperados.Mappers;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.GetEsperadoById
{
    public class GetEsperadoByIdQuery : IGetEsperadoByIdQuery
    {
        private readonly IEsperadosRepository _esperadosRepository;

        public GetEsperadoByIdQuery(IEsperadosRepository esperadosRepository)
        {
            _esperadosRepository = esperadosRepository;
        }

        public async Task<EsperadoCreateDto> Execute(int id)
        {
            var esperado = await _esperadosRepository.GetByIdAsync(id);
            return esperado != null ? EsperadoMapper.ToDto(esperado) : null;
        }
    }
} 