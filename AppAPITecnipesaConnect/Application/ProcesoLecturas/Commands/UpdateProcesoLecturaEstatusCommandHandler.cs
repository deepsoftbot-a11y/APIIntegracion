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
using System.Runtime.InteropServices.WindowsRuntime;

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
                _logger.Information("Iniciando actualización de estatus para proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);

                // Validar el DTO
                var validationResult = await _validator.ValidateAsync(request.Dto, cancellationToken);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    _logger.Warning("Error de validación al actualizar estatus: {Errors}", errors);
                    return new ResultDto { Success = false, Message = errors };
                }

                // Obtener el proceso de lectura
                var procesoLectura = _procesoLecturasRepository.ReadByidLectura(request.Dto.ID_Lectura);
                if (procesoLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    return new ResultDto { Success = false, Message = "No se encontró el proceso de lectura" };
                }

                // Si se está intentando activar el proceso (Estado_Lectura = 1), verificar que no haya otro proceso activo
                if (request.Dto.Estado_Lectura == 1)
                {
                    var ubicacion = new Ubicaciones_mdl
                    {
                        Instalacion = procesoLectura.INS_Clave,
                        Almacen = procesoLectura.ALM_Clave,
                        Zona = procesoLectura.ZON_Clave
                    };

                    var procesosActivos = _procesoLecturasRepository.ReadByUbicacionActivos(ubicacion);
                    var otrosProcesosActivos = procesosActivos.Where(x => x.FOL_Folio != request.Dto.ID_Lectura).ToList();

                    if (otrosProcesosActivos.Any())
                    {
                        var errorMsg = "Ya existe un proceso de lectura activo en esta ubicación";
                        _logger.Warning("No se puede activar el proceso {ID_Lectura} porque {Error}", request.Dto.ID_Lectura, errorMsg);
                        return new ResultDto { Success = false, Message = errorMsg };
                    }
                }

                //Verificacion de Control_Baliza
                if (!UpdateControlBaliza(request, procesoLectura.FOL_ControlBaliza).Result.Success)
                {
                    _logger.Warning("No se pudo comprobar el estatus de la baliza de control para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    return new ResultDto { Success = false, Message = "No se cuenta con la baliza de control" };
                }

                // Actualizar el estatus
                if (request.Dto.Estado_Lectura != null)
                {
                    procesoLectura.FOL_Estatus = request.Dto.Estado_Lectura ?? 0;
                    var resultado = _procesoLecturasRepository.Update(procesoLectura);

                    if (!resultado)
                    {
                        _logger.Warning("No se pudo actualizar el estatus del proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                        return new ResultDto { Success = false, Message = "No se pudo actualizar el estatus del proceso de lectura" };
                    }
                }


                _logger.Information("Estatus actualizado exitosamente para el proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                return new ResultDto { Success = true, Message = "Estatus actualizado exitosamente" };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el estatus del proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                return new ResultDto { Success = false, Message = ex.Message };
            }
        }

        public async Task<ResultDto> UpdateControlBaliza(UpdateProcesoLecturaEstatusCommand request, bool PermisoBaliza)
        {
            bool requiereBaliza =
                (request.Dto.Avisador_Acustico.HasValue && request.Dto.Avisador_Acustico.Value >= -1) ||
                (request.Dto.Ambar.HasValue && request.Dto.Ambar.Value >= -1) ||
                (request.Dto.Rojo.HasValue && request.Dto.Rojo.Value >= -1) ||
                (request.Dto.Verde.HasValue && request.Dto.Verde.Value >= -1) ||
                (request.Dto.Azul.HasValue && request.Dto.Azul.Value >= -1);

            var controlBalizaDto = new ControlBalizaDto
            {
                Avisador_Acustico = request.Dto.Avisador_Acustico,
                Ambar = request.Dto.Ambar,
                Rojo = request.Dto.Rojo,
                Verde = request.Dto.Verde,
                Azul = request.Dto.Azul
            };

            if (!requiereBaliza || !PermisoBaliza)
            {
                _logger.Warning("No se pudo comprobar el estatus de la baliza de control para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                return new ResultDto { Success = false, Message = "No se cuenta con la baliza de control" };
            }

            return new ResultDto { Success = true, Message = "Baliza actualizada correctamente" };
        }
    }
}