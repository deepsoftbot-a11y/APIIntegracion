using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Commands.CreateEsperados
{
    public interface ICreateEsperadosCommand
    {
        Task<(bool success, List<string> errors)> Execute(List<EsperadoCreateDto> esperadosDto);
    }
} 