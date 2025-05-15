using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados
{
    public class VerificarDuplicadosEsperadosQuery : IVerificarDuplicadosEsperadosQuery
    {
        private readonly BD_TCEntities _dbContext;

        public VerificarDuplicadosEsperadosQuery(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }

        public List<string> Execute(List<RFID_ESPERADO> esperados)
        {
            var folios = esperados.Select(e => e.FOL_Folio).Distinct();
            var duplicados = new List<string>();

            foreach (var folio in folios)
            {
                var productosEnFolio = esperados.Where(e => e.FOL_Folio == folio)
                                              .Select(e => e.ESP_Producto)
                                              .ToList();
                
                var productosDuplicados = productosEnFolio.GroupBy(p => p)
                                                         .Where(g => g.Count() > 1)
                                                         .Select(g => g.Key)
                                                         .ToList();

                if (productosDuplicados.Any())
                {
                    duplicados.Add($"Existen productos duplicados en el folio {folio}: {string.Join(", ", productosDuplicados)}");
                }
            }

            return duplicados;
        }
    }
} 