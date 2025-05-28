using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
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

        /// <summary>
        /// Ejecuta la verificaci�n de duplicados de manera s�ncrona para una lista de productos esperados.
        /// Internamente llama al m�todo as�ncrono <see cref="ExecuteAsync"/> y espera su resultado.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Lista de mensajes con los resultados de la verificaci�n de duplicados.</returns>
        public List<string> Execute(List<RFID_ESPERADO> esperados)
        {
            
            return ExecuteAsync(esperados).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Ejecuta la verificaci�n de duplicados de manera as�ncrona para una lista de productos esperados.
        /// Para cada producto esperado, consulta la informaci�n existente mediante el repositorio de productos y compara los campos relevantes.
        /// Si hay discrepancias entre los datos esperados y los encontrados, agrega mensajes descriptivos y actualiza los valores del objeto esperado.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Una tarea que representa la operaci�n as�ncrona, con una lista de mensajes de verificaci�n como resultado.</returns>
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
                    CAD = esperado.ESP_FC?.ToString("yyyy-MM-dd"),
                    NS = esperado.ESP_NS,
                    Dato1 = esperado.ESP_Dato1,
                    Dato2 = esperado.ESP_Dato2
                };

                var encontrado = _productoRepository.FindByParam(dto);

                if (encontrado == null)
                {
                    mensajes.Add($"No existe el producto {esperado.ESP_Producto} con los parámetros proporcionados.");
                }
                else // Se modificó el tratamiento de cada uno de los campos de los esperados
                {
                    void CompararCampo(string nombreCampo, string valorEsperado, string valorEncontrado, Action<string> setEsperado)
                    {
                        if (!string.IsNullOrEmpty(valorEsperado))
                        {
                            if (valorEsperado != valorEncontrado)
                            {
                                mensajes.Add($"El {nombreCampo} no coincide para el producto {esperado.ESP_Producto}.");
                                setEsperado(null);
                            }
                        }
                        else if (!string.IsNullOrEmpty(valorEncontrado))
                        {
                            setEsperado(valorEncontrado);
                        }
                    }

                    // Identificador
                    CompararCampo("Identificador", esperado.ESP_IDE, encontrado.Identificador, v => esperado.ESP_IDE = v);

                    // Lote
                    CompararCampo("Lote", esperado.ESP_LO, encontrado.Lote, v => esperado.ESP_LO = v);

                    // Caducidad
                    if (esperado.ESP_FC.HasValue)
                    {
                        var cadEsperado = esperado.ESP_FC.Value.ToString("yyyy-MM-dd");
                        if (cadEsperado != encontrado.CAD)
                        {
                            mensajes.Add($"La Caducidad no coincide para el producto {esperado.ESP_Producto}.");
                            esperado.ESP_FC = null;
                        }
                    }
                    else if (!string.IsNullOrEmpty(encontrado.CAD))
                    {
                        if (DateTime.TryParse(encontrado.CAD, out var cadEncontrado))
                            esperado.ESP_FC = cadEncontrado;
                    }

                    // Número de Serie
                    CompararCampo("Número de Serie", esperado.ESP_NS, encontrado.NS, v => esperado.ESP_NS = v);

                    // Dato1
                    CompararCampo("Dato1", esperado.ESP_Dato1, encontrado.Dato1, v => esperado.ESP_Dato1 = v);

                    // Dato2
                    CompararCampo("Dato2", esperado.ESP_Dato2, encontrado.Dato2, v => esperado.ESP_Dato2 = v);
                }
            }

            return mensajes;
        }
    }
}