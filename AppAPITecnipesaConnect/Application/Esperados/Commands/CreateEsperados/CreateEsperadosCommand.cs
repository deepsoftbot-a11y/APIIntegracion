using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios;
using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Esperados.Mappers;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Esperados.Commands.CreateEsperados
{
    public class CreateEsperadosCommand : ICreateEsperadosCommand
    {
        private readonly IEsperadosRepository _esperadosRepository;
        private readonly IVerificarDuplicadosEsperadosQuery _verificarDuplicadosQuery;
        private readonly IVerificarFoliosExistentesQuery _verificarFoliosQuery;
        private readonly IProductoRepository _productoRepository;
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;

        public CreateEsperadosCommand(
            IEsperadosRepository esperadosRepository,
            IProductoRepository productoRepository,
            IVerificarDuplicadosEsperadosQuery verificarDuplicadosQuery,
            IVerificarFoliosExistentesQuery verificarFoliosQuery,
            IProcesoLecturasRepository procesoLecturasRepository)
        {
            _esperadosRepository = esperadosRepository ?? throw new ArgumentNullException(nameof(esperadosRepository));
            _productoRepository = productoRepository ?? throw new ArgumentNullException(nameof(productoRepository));
            _verificarDuplicadosQuery = verificarDuplicadosQuery ?? throw new ArgumentNullException(nameof(verificarDuplicadosQuery));
            _verificarFoliosQuery = verificarFoliosQuery ?? throw new ArgumentNullException(nameof(verificarFoliosQuery));
            _procesoLecturasRepository = procesoLecturasRepository ?? throw new ArgumentNullException(nameof(procesoLecturasRepository));
        }

        public async Task<(bool success, List<string> errors)> Execute(List<EsperadoCreateDto> esperadosDto)
        {
            try
            {               
                // Convertir DTOs a entidades
                var esperados = EsperadoMapper.ToEntityList(esperadosDto);

                // Procesar esperados (crear nuevos o actualizar existentes)
                var resultado = await ProcessEsperados(esperados);
                
                // Verificar si se procesaron todos los esperados
                if (resultado == null || !resultado.Any())
                {
                    return (false, new List<string> { "No se pudo procesar ningún esperado" });
                }

                if (resultado.Count != esperadosDto.Count)
                {
                    return (false, new List<string> { $"Solo se procesaron {resultado.Count} de {esperadosDto.Count} esperados" });
                }

                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                return (false, new List<string> { $"Error al crear los esperados: {ex.Message}" });
            }
        }

        private async Task<List<string>> ValidateBusinessRules(List<EsperadoCreateDto> esperadosDto)
        {
            var errors = new List<string>();
            var procesosValidados = new HashSet<string>();
            var productosValidados = new HashSet<string>();

            foreach (var esperado in esperadosDto)
            {
                // Validar proceso de lectura (solo una vez por ID)
                if (!procesosValidados.Contains(esperado.ID_Lectura))
                {
                    var proceso = _procesoLecturasRepository.ReadByidLectura(esperado.ID_Lectura);
                    if (proceso == null)
                    {
                        errors.Add($"No existe el proceso de lectura con ID: {esperado.ID_Lectura}");
                    }
                    else if (!proceso.FOL_Validador)
                    {
                        errors.Add($"El proceso de lectura {esperado.ID_Lectura} no tiene validador configurado");
                    }
                    procesosValidados.Add(esperado.ID_Lectura);
                }

                // Validar producto (solo una vez por producto)
                if (!productosValidados.Contains(esperado.Producto))
                {
                    if (_productoRepository.FindByParam(new EsperadoCreateDto { Producto = esperado.Producto }) == null)
                    {
                        errors.Add($"No existe el producto con clave: {esperado.Producto}");
                    }
                    productosValidados.Add(esperado.Producto);
                }
            }

            return errors;
        }

        private async Task<List<RFID_ESPERADO>> ProcessEsperados(List<RFID_ESPERADO> esperados)
        {
            var resultado = new List<RFID_ESPERADO>();

            foreach (var esperado in esperados)
            {
                // Buscar si ya existe un esperado con los mismos datos en la base de datos
                var existentes = await _esperadosRepository.GetByFolioAsync(esperado.FOL_Folio);
                var duplicado = existentes.FirstOrDefault(e =>
                    e.ESP_Producto == esperado.ESP_Producto &&
                    e.ESP_NS == esperado.ESP_NS &&                        
                    e.ESP_IDE == esperado.ESP_IDE &&
                    e.ESP_LO == esperado.ESP_LO &&
                    e.ESP_FC == esperado.ESP_FC &&
                    e.ESP_Dato1 == esperado.ESP_Dato1 &&
                    e.ESP_Dato2 == esperado.ESP_Dato2
                );

                if (duplicado != null)
                {
                    // Actualizar cantidad del esperado existente
                    duplicado.ESP_Cantidad += esperado.ESP_Cantidad;
                    var actualizado = await _esperadosRepository.UpdateAsync(duplicado);
                    if (actualizado != null)
                        resultado.Add(actualizado);
                }
                else
                {
                    // Crear nuevo esperado
                    var creado = await _esperadosRepository.CreateAsync(esperado);
                    if (creado != null)
                        resultado.Add(creado);
                }
            }

            return resultado;
        }
    }
} 