using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios
{
    public interface IVerificarFoliosExistentesQuery
    {
        List<string> Execute(List<RFID_ESPERADO> esperados);
    }
} 