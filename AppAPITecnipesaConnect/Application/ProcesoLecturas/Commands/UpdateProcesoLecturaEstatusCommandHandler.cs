using MediatR;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using FluentValidation;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands
{
    public class UpdateProcesoLecturaEstatusCommandHandler : IRequestHandler<UpdateProcesoLecturaEstatusCommand, ResultDto>
    {
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;
        private readonly IValidator<UpdateProcesoLecturaEstatusDto> _validator;
        private readonly ILogger _logger;

        public UpdateProcesoLecturaEstatusCommandHandler(
            IProcesoLecturasRepository procesoLecturasRepository,
            IValidator<UpdateProcesoLecturaEstatusDto> validator)
        {
            _procesoLecturasRepository = procesoLecturasRepository;
            _validator = validator;
            _logger = Log.ForContext<UpdateProcesoLecturaEstatusCommandHandler>();
        }

        public async Task<ResultDto> Handle(UpdateProcesoLecturaEstatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando actualización de estatus para proceso de lectura: {IdLectura}", request.Dto.IdLectura);

                // Validar el DTO
                var validationResult = await _validator.ValidateAsync(request.Dto, cancellationToken);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    _logger.Warning("Error de validación al actualizar estatus: {Errors}", errors);
                    return new ResultDto { Success = false, Message = errors };
                }

                // Obtener el proceso de lectura
                var procesoLectura = _procesoLecturasRepository.ReadByidLectura(request.Dto.IdLectura);
                if (procesoLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {IdLectura}", request.Dto.IdLectura);
                    return new ResultDto { Success = false, Message = "No se encontró el proceso de lectura" };
                }

                // Si se está intentando activar el proceso (estatus = 1), verificar que no haya otro proceso activo
                if (request.Dto.Estatus == 1)
                {
                    var ubicacion = new Ubicaciones_mdl 
                    { 
                        Instalacion = procesoLectura.INS_Clave, 
                        Almacen = procesoLectura.ALM_Clave, 
                        Zona = procesoLectura.ZON_Clave 
                    };

                    var procesosActivos = _procesoLecturasRepository.ReadByUbicacionActivos(ubicacion);
                    var otrosProcesosActivos = procesosActivos.Where(x => x.FOL_Folio != request.Dto.IdLectura).ToList();

                    if (otrosProcesosActivos.Any())
                    {
                        var errorMsg = "Ya existe un proceso de lectura activo en esta ubicación";
                        _logger.Warning("No se puede activar el proceso {IdLectura} porque {Error}", request.Dto.IdLectura, errorMsg);
                        return new ResultDto { Success = false, Message = errorMsg };
                    }
                }

                // Actualizar el estatus
                procesoLectura.FOL_Estatus = request.Dto.Estatus;
                var resultado = _procesoLecturasRepository.Update(procesoLectura);

                if (!resultado)
                {
                    _logger.Warning("No se pudo actualizar el estatus del proceso de lectura: {IdLectura}", request.Dto.IdLectura);
                    return new ResultDto { Success = false, Message = "No se pudo actualizar el estatus del proceso de lectura" };
                }

                _logger.Information("Estatus actualizado exitosamente para el proceso de lectura: {IdLectura}", request.Dto.IdLectura);
                return new ResultDto { Success = true, Message = "Estatus actualizado exitosamente" };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el estatus del proceso de lectura: {IdLectura}", request.Dto.IdLectura);
                return new ResultDto { Success = false, Message = ex.Message };
            }
        }
    }
} 