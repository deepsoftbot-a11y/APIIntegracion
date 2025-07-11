using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados
{
    public interface IVerificarDuplicadosEsperadosQuery
    {
        /// <summary>
        /// Ejecuta la verificación de duplicados de manera síncrona.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Lista de mensajes con los resultados de la verificación de duplicados.</returns>
        List<string> Execute(List<RFID_ESPERADO> esperados);

        /// <summary>
        /// Ejecuta la verificación de duplicados de manera asíncrona.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Una tarea que representa la operación asíncrona, con una lista de mensajes de verificación como resultado.</returns>
        Task<List<string>> ExecuteAsync(List<RFID_ESPERADO> esperados);
    }
} 