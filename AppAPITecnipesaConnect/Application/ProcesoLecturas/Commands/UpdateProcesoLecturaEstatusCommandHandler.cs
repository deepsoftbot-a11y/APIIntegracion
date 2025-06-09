using AppAPITecnipesaConnect.Domain.Mapa.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using FluentValidation;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Security.Policy;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Commands
{
    /// <summary>
    /// Manejador para actualizar el estatus de un proceso de lectura.
    /// </summary>
    public class UpdateProcesoLecturaEstatusCommandHandler : IRequestHandler<UpdateProcesoLecturaEstatusCommand, ResultDto>
    {
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;
        private readonly IValidator<UpdateProcesoLecturaEstatusDto> _validator;
        private readonly IMqttPublisherService _mqttPublisherService;
        private readonly IMapaRepository _mapaRepository;
        private readonly ILogger _logger;

        /// <summary>
        /// Constructor para inicializar las dependencias del manejador.
        /// </summary>
        /// <param name="procesoLecturasRepository">Repositorio de procesos de lectura.</param>
        /// <param name="validator">Validador para el DTO de actualización.</param>
        /// <param name="mqttPublisherService">Servicio para publicar mensajes MQTT.</param>
        /// <param name="mapaRepository">Repositorio de mapas.</param>
        public UpdateProcesoLecturaEstatusCommandHandler(
            IProcesoLecturasRepository procesoLecturasRepository,
            IValidator<UpdateProcesoLecturaEstatusDto> validator,
            IMqttPublisherService mqttPublisherService,
            IMapaRepository mapaRepository)
        {
            _procesoLecturasRepository = procesoLecturasRepository;
            _validator = validator;
            _mqttPublisherService = mqttPublisherService;
            _mapaRepository = mapaRepository;
            _logger = Log.ForContext<UpdateProcesoLecturaEstatusCommandHandler>();
        }

        /// <summary>
        /// Maneja la solicitud para actualizar el estatus de un proceso de lectura.
        /// </summary>
        /// <param name="request">Comando con los datos de la solicitud.</param>
        /// <param name="cancellationToken">Token de cancelación.</param>
        /// <returns>Resultado de la operación.</returns>
        public async Task<ResultDto> Handle(UpdateProcesoLecturaEstatusCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Iniciando actualización de estatus para proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                _logger.Debug("Datos recibidos en request.Dto: {@Dto}", request.Dto);

                List<string> errores = new List<string>();
                List<string> warnings = new List<string>();

                // Validar el DTO
                var validationResult = await _validator.ValidateAsync(request.Dto, cancellationToken);
                _logger.Debug("Resultado de validación: {IsValid}, Errores: {Errors}", validationResult.IsValid, validationResult.Errors);
                if (!validationResult.IsValid)
                {
                    var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
                    _logger.Warning("Error de validación al actualizar estatus: {Errors}", errors);
                    return new ResultDto { Success = false, Message = errors };
                }

                // Obtener el proceso de lectura
                var procesoLectura = _procesoLecturasRepository.ReadByidLectura(request.Dto.ID_Lectura);
                var estadoLectura = request.Dto.Estado_Lectura;
                _logger.Debug("ProcesoLectura recuperado: {@ProcesoLectura}", procesoLectura);

                if (procesoLectura == null)
                {
                    var Ubicacion = new Ubicaciones_mdl
                    {
                        Instalacion = request.Dto.Instalacion,
                        Almacen = request.Dto.Almacen,
                        Zona = request.Dto.Zona
                    };

                    var procesos = _procesoLecturasRepository.ReadByUbicacion(Ubicacion);
                    var cantidadProcesos = procesos.Count;

                    switch (cantidadProcesos)
                    {
                        case 0:
                            // No hay procesos en la ubicación
                            return new ResultDto
                            {
                                Success = false,
                                Message = "No se encontró ningún proceso de lectura en la ubicación.",
                                Errors = new List<string>(),
                                Warnings = new List<string>()
                            };
                        case 1:
                            procesoLectura = procesos.First();
                            if (procesoLectura.FOL_Estatus == 3) 
                            {
                                _logger.Warning("No se encontró el proceso de lectura con ID: {ID_Lectura}", request.Dto.ID_Lectura);
                                return new ResultDto { Success = false, Message = "No se encontró el proceso de lectura o ya se encuentra finalizado." };
                            }
                            request.Dto.ID_Lectura = procesoLectura.FOL_Folio; // Asignar el ID del proceso encontrado
                            break;
                        default:
                            // Hay más de un proceso en la ubicación
                            var procesosWarnings = procesos.Where(p => p.FOL_Estatus != 3).Select(p => p.FOL_Folio).ToList();
                            return new ResultDto
                            {
                                Success = false,
                                Message = "Existen múltiples procesos de lectura en la ubicación.",
                                Errors = new List<string>(),
                                Warnings = procesosWarnings
                            };
                    }
                }

                if (/*procesoLectura == null || */procesoLectura.FOL_Estatus == 3)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    return new ResultDto { Success = false, Message = "No se encontró el proceso de lectura o ya se encuentra finalizado." };
                }

                //Verificacion de Control_Baliza
                _logger.Debug("Verificando control de baliza con permiso: {PermisoBaliza}", procesoLectura.FOL_ControlBaliza);

                var balizaResult = await UpdateControlBaliza(request,
                    procesoLectura.FOL_ControlBaliza,
                    procesoLectura.INS_Clave,
                    procesoLectura.ALM_Clave,
                    procesoLectura.ZON_Clave);

                _logger.Debug("Resultado de UpdateControlBaliza: {@BalizaResult}", balizaResult);

                if (!balizaResult.Success)
                {
                    _logger.Warning("Error al actualizar baliza: {Message}", balizaResult.Message);
                    errores.Add(balizaResult.Message);
                }
                else
                {
                    _logger.Information("Baliza actualizada correctamente para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    warnings.Add(balizaResult.Message);
                }

                // Actualizar el estatus
                if (request.Dto.Estado_Lectura != null)
                {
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
                        _logger.Debug("Procesos activos encontrados para la ubicación: {@Ubicacion}, {@ProcesosActivos}", ubicacion, procesosActivos);
                        var otrosProcesosActivos = procesosActivos.Where(x => x.FOL_Folio != request.Dto.ID_Lectura).ToList();

                        if (otrosProcesosActivos.Any())
                        {
                            var errorMsg = "Ya existe un proceso de lectura activo en esta ubicación";
                            _logger.Warning("No se puede activar el proceso {ID_Lectura} porque {Error}. Otros procesos activos: {@OtrosProcesosActivos}", request.Dto.ID_Lectura, errorMsg, otrosProcesosActivos);
                            return new ResultDto { Success = false, Message = errorMsg, Errors = errores, Warnings = warnings };
                        }
                    }

                    _logger.Debug("Actualizando estatus del proceso de lectura. Estado anterior: {EstadoAnterior}, Nuevo estado: {NuevoEstado}", procesoLectura.FOL_Estatus, request.Dto.Estado_Lectura);
                    procesoLectura.FOL_Estatus = request.Dto.Estado_Lectura ?? 0;
                    var resultado = _procesoLecturasRepository.Update(procesoLectura);
                    _logger.Debug("Resultado de actualización en repositorio: {Resultado}", resultado);

                    if (!resultado)
                    {
                        _logger.Warning("No se pudo actualizar el estatus del proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                        return new ResultDto { Success = false, Message = "No se pudo actualizar el estatus del proceso de lectura", Errors = errores, Warnings = warnings };
                    }

                    // comunicar por websocket

                    var macaddress = _mapaRepository.getByUbicacion(procesoLectura.INS_Clave, procesoLectura.ALM_Clave, procesoLectura.ZON_Clave).Select(y => y.RFID_LECTOR.LEC_MAC).Distinct().ToList();

                    foreach (var mac in macaddress)
                    {
                        var reader = new ReaderDto
                        {
                            macaddress = mac,
                            ip = "",
                            port = 1
                        };

                        _logger.Debug("Intentando publicar en MQTT: {Topic}, Payload: {@Payload}", $"{mac}/InfoProcess", reader);

                        var publicado = await _mqttPublisherService.PublishAsync($"{mac}/InfoProcess", reader);

                        _logger.Debug("Resultado de publicación MQTT: {Publicado} MAC: {macaddress}", publicado, mac);

                        if (!publicado)
                        {
                            _logger.Warning("No se pudo publicar el estado del proceso por MQTT para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                            errores.Add("Error al publicar el estado del proceso por MQTT");
                        }

                    }
                }

                return new ResultDto
                {
                    Success = true,
                    Message = "La actualización realizada, verifica la información.",
                    Errors = errores,
                    Warnings = warnings
                };
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el estatus del proceso de lectura: {ID_Lectura}. Datos de request: {@Dto}", request.Dto.ID_Lectura, request.Dto);
                return new ResultDto { Success = false, Message = ex.Message };
            }
        }

        private async Task<ResultDto> UpdateControlBaliza(UpdateProcesoLecturaEstatusCommand request, bool PermisoBaliza, string instalacion, string almacen, string zona)
        {
            bool requiereBaliza =
                (request.Dto.Avisador_Acustico.HasValue && request.Dto.Avisador_Acustico.Value >= -1) ||
                (request.Dto.Ambar.HasValue && request.Dto.Ambar.Value >= -1) ||
                (request.Dto.Rojo.HasValue && request.Dto.Rojo.Value >= -1) ||
                (request.Dto.Verde.HasValue && request.Dto.Verde.Value >= -1) ||
                (request.Dto.Azul.HasValue && request.Dto.Azul.Value >= -1);

            _logger.Debug("PermisoBaliza: {PermisoBaliza}, RequiereBaliza: {RequiereBaliza}", PermisoBaliza, requiereBaliza);

            if (!requiereBaliza)
            {
                _logger.Debug("No se requiere baliza de control para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                return new ResultDto { Success = true, Message = "No se requiere baliza de control" };
            }

            var controlBalizaDto = new ControlBalizaDto
            {
                Avisador_Acustico = request.Dto.Avisador_Acustico,
                Ambar = request.Dto.Ambar,
                Rojo = request.Dto.Rojo,
                Verde = request.Dto.Verde,
                Azul = request.Dto.Azul
            };

            _logger.Debug("Datos para ControlBalizaDto: {@ControlBalizaDto}", controlBalizaDto);

            if (!PermisoBaliza)
            {
                _logger.Warning("No se pudo comprobar el estatus de la baliza de control para el ID: {ID_Lectura}. PermisoBaliza: {PermisoBaliza}, RequiereBaliza: {RequiereBaliza}", request.Dto.ID_Lectura, PermisoBaliza, requiereBaliza);
                return new ResultDto { Success = false, Message = "No se cuenta con la baliza de control" };
            }

            var macaddress = _mapaRepository.getByUbicacion(instalacion, almacen, zona).Select(y => y.RFID_LECTOR.LEC_MAC).Distinct().ToList();

            foreach (var item in macaddress)
            {
                _logger.Debug("Intentando publicar en MQTT: {Topic}, Payload: {@Payload}", $"{item}/Lights", controlBalizaDto);

                var publicado = await _mqttPublisherService.PublishAsync($"{item}/Lights", controlBalizaDto);

                _logger.Debug("Resultado de publicación MQTT: {Publicado} MAC: {macaddress}", publicado, item);

                if (!publicado)
                {
                    _logger.Warning("No se pudo publicar el control de baliza por MQTT para el ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    return new ResultDto { Success = false, Message = "Error al publicar el control de baliza" };
                }
            }

            return new ResultDto { Success = true, Message = "Baliza actualizada correctamente" };
        }
    }
}