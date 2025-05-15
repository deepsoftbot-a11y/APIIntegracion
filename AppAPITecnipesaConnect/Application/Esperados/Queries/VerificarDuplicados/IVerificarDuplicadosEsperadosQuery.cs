using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados
{
    public interface IVerificarDuplicadosEsperadosQuery
    {
        List<string> Execute(List<RFID_ESPERADO> esperados);
    }
} 