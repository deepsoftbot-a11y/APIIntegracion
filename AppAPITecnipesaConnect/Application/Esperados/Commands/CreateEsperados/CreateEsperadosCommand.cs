using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios;
using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Esperados.Mappers;
using AppAPITecnipesaConnect.Domain.Esperados.Validators;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Lecturas;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using FluentValidation;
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
        private readonly EsperadoValidator _validator;
        private readonly IProductoRepository _FindByParam;
        private readonly IEsperadosRepository _GetByIdAsync;
        private readonly IProcesoLecturasRepository _ReadByidLectura;
        private readonly IEsperadosRepository _UpdateAsync;

        public CreateEsperadosCommand(
            IEsperadosRepository esperadosRepository,
            IProductoRepository FindByParam,
            IEsperadosRepository GetByIdAsync,
            IEsperadosRepository UpdateAsync,
            IVerificarDuplicadosEsperadosQuery verificarDuplicadosQuery,
            IVerificarFoliosExistentesQuery verificarFoliosQuery,
            IProcesoLecturasRepository procesoLecturasRepository)
        {
            _esperadosRepository = esperadosRepository ?? throw new ArgumentNullException(nameof(esperadosRepository));
            _verificarDuplicadosQuery = verificarDuplicadosQuery ?? throw new ArgumentNullException(nameof(verificarDuplicadosQuery));
            _verificarFoliosQuery = verificarFoliosQuery ?? throw new ArgumentNullException(nameof(verificarFoliosQuery));
            _ReadByidLectura = procesoLecturasRepository;
            _FindByParam = FindByParam;
            _GetByIdAsync = GetByIdAsync;
            _UpdateAsync = UpdateAsync;
            _validator = new EsperadoValidator();
        }

        public async Task<(bool success, List<string> errors)> Execute(List<EsperadoCreateDto> esperadosDto)
        {
            try
            {               
                if (esperadosDto == null || !esperadosDto.Any())
                {
                    return (false, new List<string> { "No se proporcionaron esperados para crear" });
                }

                // Validar DTOs
                var validationErrors = new List<string>();
                foreach (var esperado in esperadosDto)
                {
                    var validationResult = await _validator.ValidateAsync(esperado);
                    if (!validationResult.IsValid)
                    {
                        validationErrors.AddRange(validationResult.Errors.Select(e => e.ErrorMessage));
                    }
                }

                if (validationErrors.Any())
                {
                    return (false, validationErrors);
                }

                // Convertir DTOs a entidades
                var esperados = EsperadoMapper.ToEntityList(esperadosDto);
                var Encontrado = _verificarDuplicadosQuery.Execute(esperados);


                //repositorios del proceso de lectura -> consulta el proceso de lectura
                foreach (var esperado in esperadosDto)
                {
                    var proceso = _ReadByidLectura.ReadByidLectura(esperado.ID_Lectura);
                    if (proceso == null)
                    {
                        return (false, new List<string> { "No existe este proceso de lectura" });
                    }
                }

                //validacion de la clave
                foreach (var esperado in esperadosDto)
                {
                    if (_FindByParam.FindByParam(new EsperadoCreateDto { Producto = esperado.Producto }) == null)
                    {
                        return (false, new List<string> { "No existe esta clave" });
                    }
                }

                //validacion del validador
                foreach (var esperado in esperadosDto)
                {
                    var proceso = _ReadByidLectura.ReadByidLectura(esperado.ID_Lectura);
                    if (proceso == null || !proceso.FOL_Validador)
                    {
                        return (false, new List<string> { "Proceso sin validador" });
                    }
                }


                // Verificar duplicados
                var duplicadosMensaje = _verificarDuplicadosQuery.Execute(esperados);
                if (duplicadosMensaje.Any())
                {
                    // Agrega los mensajes de duplicados a la lista de errores, pero no termina el proceso
                    return (false, duplicadosMensaje);
                }

                //// Verificar folios existentes
                //var foliosExistentes = _verificarFoliosQuery.Execute(esperados);
                //if (foliosExistentes.Any())
                //{
                //    return (false, foliosExistentes);
                //}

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
                        // Actualizar cantidad (puedes actualizar otros campos si lo necesitas)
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

                // Crear esperados
                //var resultado = await _esperadosRepository.CreateEsperados(esperados);
                
                // Verificar si se crearon todos los esperados
                if (resultado == null || !resultado.Any())
                {
                    return (false, new List<string> { "No se pudo crear ningún esperado" });
                }

                if (resultado.Count != esperadosDto.Count)
                {
                    return (false, new List<string> { $"Solo se crearon {resultado.Count} de {esperadosDto.Count} esperados" });
                }

                return (true, new List<string>());
            }
            catch (Exception ex)
            {
                return (false, new List<string> { $"Error al crear los esperados: {ex.Message}" });
            }
        }
    }
} 