using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarDuplicados;
using AppAPITecnipesaConnect.Application.Esperados.Queries.VerificarFolios;
using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Domain.Esperados.Interfaces;
using AppAPITecnipesaConnect.Domain.Esperados.Mappers;
using AppAPITecnipesaConnect.Domain.Esperados.Validators;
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

        public CreateEsperadosCommand(
            IEsperadosRepository esperadosRepository,
            IVerificarDuplicadosEsperadosQuery verificarDuplicadosQuery,
            IVerificarFoliosExistentesQuery verificarFoliosQuery)
        {
            _esperadosRepository = esperadosRepository ?? throw new ArgumentNullException(nameof(esperadosRepository));
            _verificarDuplicadosQuery = verificarDuplicadosQuery ?? throw new ArgumentNullException(nameof(verificarDuplicadosQuery));
            _verificarFoliosQuery = verificarFoliosQuery ?? throw new ArgumentNullException(nameof(verificarFoliosQuery));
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

                // Verificar duplicados
                var duplicados = _verificarDuplicadosQuery.Execute(esperados);
                if (duplicados.Any())
                {
                    return (false, duplicados);
                }

                //// Verificar folios existentes
                //var foliosExistentes = _verificarFoliosQuery.Execute(esperados);
                //if (foliosExistentes.Any())
                //{
                //    return (false, foliosExistentes);
                //}

                // Crear esperados
                var resultado = await _esperadosRepository.CreateEsperados(esperados);
                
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