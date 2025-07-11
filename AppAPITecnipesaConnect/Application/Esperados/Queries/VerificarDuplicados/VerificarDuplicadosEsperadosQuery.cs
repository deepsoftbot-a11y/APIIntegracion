using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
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
        private readonly IProductoRepository _productoRepository;

        public VerificarDuplicadosEsperadosQuery(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository ?? throw new ArgumentNullException(nameof(productoRepository));
        }

        /// <summary>
        /// Ejecuta la verificación de duplicados de manera síncrona para una lista de productos esperados.
        /// Internamente llama al método asíncrono <see cref="ExecuteAsync"/> y espera su resultado.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Lista de mensajes con los resultados de la verificación de duplicados.</returns>
        public List<string> Execute(List<RFID_ESPERADO> esperados)
        {
            if (esperados == null)
                throw new ArgumentNullException(nameof(esperados));

            try
            {
                return ExecuteAsync(esperados).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al ejecutar la verificación de duplicados: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Ejecuta la verificación de duplicados de manera asíncrona para una lista de productos esperados.
        /// Para cada producto esperado, consulta la información existente mediante el repositorio de productos y compara los campos relevantes.
        /// Si hay discrepancias entre los datos esperados y los encontrados, agrega mensajes descriptivos y actualiza los valores del objeto esperado.
        /// </summary>
        /// <param name="esperados">Lista de objetos RFID_ESPERADO a verificar.</param>
        /// <returns>Una tarea que representa la operación asíncrona, con una lista de mensajes de verificación como resultado.</returns>
        public async Task<List<string>> ExecuteAsync(List<RFID_ESPERADO> esperados)
        {
            if (esperados == null)
                throw new ArgumentNullException(nameof(esperados));

            if (!esperados.Any())
                return new List<string>();

            var mensajes = new List<string>();

            // Procesar los esperados en paralelo para mejorar el rendimiento
            var tareas = esperados.Select(async esperado => await ProcesarEsperadoAsync(esperado));
            var resultados = await Task.WhenAll(tareas);

            // Combinar todos los mensajes de los resultados
            foreach (var resultado in resultados)
            {
                mensajes.AddRange(resultado);
            }

            return mensajes;
        }

        /// <summary>
        /// Procesa un esperado individual de manera asíncrona.
        /// </summary>
        /// <param name="esperado">El esperado a procesar.</param>
        /// <returns>Lista de mensajes de verificación para este esperado.</returns>
        private async Task<List<string>> ProcesarEsperadoAsync(RFID_ESPERADO esperado)
        {
            var mensajes = new List<string>();

            try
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

                var encontrado = await _productoRepository.FindByParamAsync(dto);

                if (encontrado == null)
                {
                    mensajes.Add($"No existe el producto {esperado.ESP_Producto} con los parámetros proporcionados.");
                }
                else
                {
                    // Comparar y actualizar campos
                    CompararYActualizarCampo("Identificador", esperado.ESP_IDE, encontrado.Identificador, v => esperado.ESP_IDE = v, esperado.ESP_Producto, mensajes);
                    CompararYActualizarCampo("Lote", esperado.ESP_LO, encontrado.Lote, v => esperado.ESP_LO = v, esperado.ESP_Producto, mensajes);
                    CompararYActualizarCampo("Número de Serie", esperado.ESP_NS, encontrado.NS, v => esperado.ESP_NS = v, esperado.ESP_Producto, mensajes);
                    CompararYActualizarCampo("Dato1", esperado.ESP_Dato1, encontrado.Dato1, v => esperado.ESP_Dato1 = v, esperado.ESP_Producto, mensajes);
                    CompararYActualizarCampo("Dato2", esperado.ESP_Dato2, encontrado.Dato2, v => esperado.ESP_Dato2 = v, esperado.ESP_Producto, mensajes);

                    // Manejo especial para la fecha de caducidad
                    CompararYActualizarFechaCaducidad(esperado, encontrado, mensajes);
                }
            }
            catch (Exception ex)
            {
                mensajes.Add($"Error al verificar el producto {esperado.ESP_Producto}: {ex.Message}");
            }

            return mensajes;
        }

        /// <summary>
        /// Compara y actualiza un campo específico del esperado.
        /// </summary>
        /// <param name="nombreCampo">Nombre del campo para los mensajes de error.</param>
        /// <param name="valorEsperado">Valor actual en el esperado.</param>
        /// <param name="valorEncontrado">Valor encontrado en la base de datos.</param>
        /// <param name="setEsperado">Función para actualizar el valor del esperado.</param>
        /// <param name="producto">Nombre del producto para los mensajes de error.</param>
        /// <param name="mensajes">Lista de mensajes donde agregar los errores.</param>
        private void CompararYActualizarCampo(string nombreCampo, string valorEsperado, string valorEncontrado, Action<string> setEsperado, string producto, List<string> mensajes)
        {
            if (!string.IsNullOrEmpty(valorEsperado))
            {
                if (valorEsperado != valorEncontrado)
                {
                    mensajes.Add($"El {nombreCampo} no coincide para el producto {producto}.");
                    setEsperado(null);
                }
            }
            else if (!string.IsNullOrEmpty(valorEncontrado))
            {
                setEsperado(valorEncontrado);
            }
        }

        /// <summary>
        /// Compara y actualiza la fecha de caducidad del esperado.
        /// </summary>
        /// <param name="esperado">El esperado a actualizar.</param>
        /// <param name="encontrado">Los datos encontrados en la base de datos.</param>
        /// <param name="mensajes">Lista de mensajes donde agregar los errores.</param>
        private void CompararYActualizarFechaCaducidad(RFID_ESPERADO esperado, EsperadoCreateDto encontrado, List<string> mensajes)
        {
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
                {
                    esperado.ESP_FC = cadEncontrado;
                }
            }
        }
    }
}