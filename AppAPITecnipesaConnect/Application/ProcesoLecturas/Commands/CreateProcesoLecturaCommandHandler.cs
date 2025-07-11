using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using MediatR;
using Serilog;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands
{
    public class CreateProcesoLecturaCommandHandler : IRequestHandler<CreateProcesoLecturaCommand, ResultDto>
    {
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;
        private readonly IUbicacionRepository _ubicacionRepository;
        private readonly MapProcesoLectura _mapProcesoLectura;
        private readonly MapLecturas _mapLecturas;
        private readonly MapEsperado _mapEsperado;
        private readonly ILogger _logger;
        private readonly IProcesoLecturaMqttService _procesoLecturaMqttService;

        public CreateProcesoLecturaCommandHandler(
            IProcesoLecturasRepository procesoLecturasRepository,
            IUbicacionRepository ubicacionRepository,
            MapProcesoLectura mapProcesoLectura,
            MapLecturas mapLecturas,
            MapEsperado mapEsperado,
            IProcesoLecturaMqttService procesoLecturaMqttService)
        {
            _procesoLecturasRepository = procesoLecturasRepository;
            _ubicacionRepository = ubicacionRepository;
            _mapProcesoLectura = mapProcesoLectura;
            _mapLecturas = mapLecturas;
            _mapEsperado = mapEsperado;
            _procesoLecturaMqttService = procesoLecturaMqttService;
            _logger = Log.ForContext<CreateProcesoLecturaCommandHandler>();
        }

        public async Task<ResultDto> Handle(CreateProcesoLecturaCommand request, CancellationToken cancellationToken)
        {
            var result = new ResultDto();
            try
            {
                var dto = request.Dto;
                _logger.Information("Iniciando creación de proceso de lectura para Folio: {Folio}", dto.ID_Lectura);

                // Verificar si ya existe el proceso
                var procesoExistente = _procesoLecturasRepository.ReadByidLectura(dto.ID_Lectura);
                if (procesoExistente != null)
                {
                    var warningMsg = $"Ya existe un proceso de lectura con el ID: {dto.ID_Lectura}";
                    _logger.Warning(warningMsg);
                    result.Success = false;
                    result.Warnings.Add(warningMsg);
                    result.Message = warningMsg;
                    return result;
                }

                // Verificar si existe la ubicación
                var ubicacion = new Ubicaciones_mdl
                {
                    Instalacion = dto.Instalacion,
                    Almacen = dto.Almacen,
                    Zona = dto.Zona
                };

                if (!_ubicacionRepository.ExisteUbicacion(ubicacion))
                {
                    var errorMsg = $"No existe la ubicación especificada - Instalación: {dto.Instalacion}, Almacén: {dto.Almacen}, Zona: {dto.Zona}";
                    _logger.Warning(errorMsg);
                    result.Success = false;
                    result.Errors.Add(errorMsg);
                    result.Message = errorMsg;
                    return result;
                }

                // Si se está intentando activar el proceso (estatus = 1), verificar que no haya otro proceso activo
                if (dto.Estatus == 1)
                {
                    var procesosActivos = _procesoLecturasRepository.ReadByUbicacionActivos(ubicacion);
                    var otrosProcesosActivos = procesosActivos.Where(x => x.FOL_Folio != dto.ID_Lectura).ToList();

                    if (otrosProcesosActivos.Any())
                    {
                        dto.Estatus = 2;
                    }
                }

                // Mapear y crear el proceso de lectura
                var procesoLectura = _mapProcesoLectura.ProcesoLecturaDTO(dto);

                // Crear el proceso de lectura
                var creado = _procesoLecturasRepository.CreateProcesoLectura(procesoLectura);

                if (creado)
                {
                    var successMsg = $"Proceso de lectura creado exitosamente con el ID: {procesoLectura.FOL_Folio}";
                    _logger.Information(successMsg);
                    result.Success = true;
                    result.Message = successMsg;

                    // Notificar activación por MQTT si el proceso está activo
                    if (procesoLectura.FOL_Estatus == 1)
                    {
                        var notificacionExitosa = await _procesoLecturaMqttService.NotificarActivacionProcesoAsync(
                            dto, dto.Instalacion, dto.Almacen, dto.Zona);

                        if (!notificacionExitosa)
                        {
                            _logger.Warning("No se pudo completar la notificación MQTT para el proceso: {ID_Lectura}", request.Dto.ID_Lectura);
                            // No fallamos la operación principal por problemas de MQTT
                        }
                    }
                }
                else
                {
                    var errorMsg = $"Error al crear el proceso de lectura con el ID: {procesoLectura.FOL_Folio}";
                    _logger.Error(errorMsg);
                    result.Success = false;
                    result.Errors.Add(errorMsg);
                    result.Message = errorMsg;
                }

                return result;
            }
            catch (Exception ex)
            {
                var errorMsg = $"Error al crear el proceso de lectura con el ID: {request.Dto?.ID_Lectura}: {ex.Message}";
                _logger.Error(ex, errorMsg);
                result.Success = false;
                result.Errors.Add(errorMsg);
                result.Message = errorMsg;
                return result;
            }
        }
    }
}