using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados
{
    public class VerificarDuplicadosEsperadosQuery : IVerificarDuplicadosEsperadosQuery
    {
        private readonly BD_TCEntities _dbContext;
        private readonly IProductoRepository _productoRepository;

        public VerificarDuplicadosEsperadosQuery(BD_TCEntities dbContext, IProductoRepository productoRepository)
        {
            _dbContext = dbContext;
            _productoRepository = productoRepository;
        }

        // Implementación del método requerido por la interfaz
        public List<string> Execute(List<RFID_ESPERADO> esperados)
        {
            // Lógica básica para cumplir con la interfaz
            return ExecuteAsync(esperados).GetAwaiter().GetResult();
        }

        // Método existente
        public async Task<List<string>> ExecuteAsync(List<RFID_ESPERADO> esperados)
        {
            var mensajes = new List<string>();

            foreach (var esperado in esperados)
            {
                var dto = new EsperadoCreateDto
                {
                    Producto = esperado.ESP_Producto,
                    Identificador = esperado.ESP_IDE,
                    Lote = esperado.ESP_LO,
                    CAD = esperado.ESP_FC?.ToString("yyyy-MM-dd HH:mm:ss"),
                    NS = esperado.ESP_NS,
                    Dato1 = esperado.ESP_Dato1,
                    Dato2 = esperado.ESP_Dato2
                };

                var encontrado = _productoRepository.FindByParam(dto);

                if (encontrado == null)
                {
                    mensajes.Add($"No existe el producto {esperado.ESP_Producto} con los parámetros proporcionados.");
                }
                else
                {
                    var faltantes = new List<string>();
                    if (string.IsNullOrEmpty(encontrado.Identificador) && !string.IsNullOrEmpty(esperado.ESP_IDE))
                        faltantes.Add("Identificador");
                    if (string.IsNullOrEmpty(encontrado.Lote) && !string.IsNullOrEmpty(esperado.ESP_LO))
                        faltantes.Add("Lote");
                    if (string.IsNullOrEmpty(encontrado.CAD) && esperado.ESP_FC.HasValue)
                        faltantes.Add("Caducidad");
                    if (string.IsNullOrEmpty(encontrado.NS) && !string.IsNullOrEmpty(esperado.ESP_NS))
                        faltantes.Add("Numero_Serie");
                    if (string.IsNullOrEmpty(encontrado.Dato1) && !string.IsNullOrEmpty(esperado.ESP_Dato1))
                        faltantes.Add("Dato1");
                    if (string.IsNullOrEmpty(encontrado.Dato2) && !string.IsNullOrEmpty(esperado.ESP_Dato2))
                        faltantes.Add("Dato2");

                    if (faltantes.Any())
                    {
                        mensajes.Add($"Faltan los siguientes parámetros en BD para el producto {esperado.ESP_Producto}: {string.Join(", ", faltantes)}");
                    }
                }
            }

            return mensajes;
        }
    }
}