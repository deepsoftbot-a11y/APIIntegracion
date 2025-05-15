using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios
{
    public class VerificarFoliosExistentesQuery : IVerificarFoliosExistentesQuery
    {
        private readonly BD_TCEntities _dbContext;

        public VerificarFoliosExistentesQuery(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }

        public List<string> Execute(List<RFID_ESPERADO> esperados)
        {
            var folios = esperados.Select(e => e.FOL_Folio).Distinct();
            
            var foliosExistentes = _dbContext.RFID_ESPERADO
                .Where(e => folios.Contains(e.FOL_Folio))
                .Select(e => e.FOL_Folio)
                .Distinct()
                .ToList();

            return foliosExistentes.Any() 
                ? new List<string> { $"Ya existen esperados para los folios: {string.Join(", ", foliosExistentes)}" }
                : new List<string>();
        }
    }
} 