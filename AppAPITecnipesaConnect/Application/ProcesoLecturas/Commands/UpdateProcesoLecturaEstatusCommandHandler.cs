using AppAPITecnipesaConnect.Application.ProcesoLecturas.Services.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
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
        private readonly IProcesoLecturaMqttService _mqttService;
        private readonly ILogger _logger;
        private readonly IProcesoLecturaSearchService _searchService;

        // Constantes para estados del proceso
        private static class ProcesoEstatus
        {
            public const int Activo = 1;
            public const int Pausado = 2;
            public const int Finalizado = 3;
        }

        /// <summary>
        /// Constructor para inicializar las dependencias del manejador.
        /// </summary>
        /// <param name="procesoLecturasRepository">Repositorio de procesos de lectura.</param>
        /// <param name="mqttService">Servicio MQTT para procesos de lectura.</param>
        /// <param name="searchService">Servicio de búsqueda de procesos de lectura.</param>
        public UpdateProcesoLecturaEstatusCommandHandler(
            IProcesoLecturasRepository procesoLecturasRepository,
            IProcesoLecturaMqttService mqttService,
            IProcesoLecturaSearchService searchService)
        {
            _procesoLecturasRepository = procesoLecturasRepository;
            _mqttService = mqttService;
            _searchService = searchService;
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

                // Buscar el proceso de lectura usando el servicio especializado
                var procesoLectura = _searchService.FindByCriteria(request.Dto);
                if (procesoLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {ID_Lectura}", request.Dto.ID_Lectura);
                    return new ResultDto { Success = false, Message = "No se encontró el proceso de lectura o ya se encuentra finalizado." };
                }

                // Verificar control de baliza
                var balizaResult = await UpdateControlBaliza(request, procesoLectura);
                if (!balizaResult.Success)
                {
                    errores.Add(balizaResult.Message);
                }
                else if (!string.IsNullOrEmpty(balizaResult.Message))
                {
                    warnings.Add(balizaResult.Message);
                }

                // Actualizar el estatus si se proporciona
                if (request.Dto.Estado_Lectura.HasValue)
                {
                    var updateResult = await UpdateProcesoEstatus(request, procesoLectura);
                    if (!updateResult.Success)
                    {
                        return new ResultDto { Success = false, Message = updateResult.Message, Errors = errores, Warnings = warnings };
                    }

                    // Publicar información del proceso por MQTT
                    var mqttResult = await _mqttService.NotificarActualizacionProcesoAsync(procesoLectura);
                    if (!mqttResult)
                    {
                        errores.Add("Error al publicar el estado del proceso por MQTT");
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

        // Los métodos FindProcesoLectura y FindProcesoLecturaByUbicacion han sido movidos al ProcesoLecturaSearchService
        // para mejor separación de responsabilidades y reutilización de código.

        /// <summary>
        /// Valida que no haya otros procesos activos en la misma ubicación.
        /// </summary>
        /// <param name="idLectura">ID del proceso actual.</param>
        /// <param name="procesoLectura">Proceso de lectura a validar.</param>
        /// <returns>Resultado de la validación.</returns>
        private ResultDto ValidateProcesoActivo(string idLectura, RFID_FOLIO_LECTURAS procesoLectura)
        {
            var ubicacion = new Ubicaciones_mdl
            {
                Instalacion = procesoLectura.INS_Clave,
                Almacen = procesoLectura.ALM_Clave,
                Zona = procesoLectura.ZON_Clave
            };

            var procesosActivos = _searchService.GetActiveProcessesByLocation(ubicacion);
            _logger.Debug("Procesos activos encontrados para la ubicación: {@Ubicacion}, {@ProcesosActivos}", ubicacion, procesosActivos);
            
            var otrosProcesosActivos = procesosActivos.Where(x => x.FOL_Folio != idLectura).ToList();

            if (otrosProcesosActivos.Any())
            {
                var errorMsg = "Ya existe un proceso de lectura activo en esta ubicación";
                _logger.Warning("No se puede activar el proceso {ID_Lectura} porque {Error}. Otros procesos activos: {@OtrosProcesosActivos}", 
                    idLectura, errorMsg, otrosProcesosActivos);
                return new ResultDto { Success = false, Message = errorMsg };
            }

            return new ResultDto { Success = true };
        }

        /// <summary>
        /// Actualiza el estatus del proceso de lectura.
        /// </summary>
        /// <param name="request">Comando con los datos de actualización.</param>
        /// <param name="procesoLectura">Proceso de lectura a actualizar.</param>
        /// <returns>Resultado de la actualización.</returns>
        private async Task<ResultDto> UpdateProcesoEstatus(UpdateProcesoLecturaEstatusCommand request, RFID_FOLIO_LECTURAS procesoLectura)
        {
            // Si se está intentando activar el proceso, validar que no haya otro activo
            if (request.Dto.Estado_Lectura == ProcesoEstatus.Activo)
            {
                var validationResult = ValidateProcesoActivo(request.Dto.ID_Lectura, procesoLectura);
                if (!validationResult.Success)
                {
                    return validationResult;
                }
            }

            _logger.Debug("Actualizando estatus del proceso de lectura. Estado anterior: {EstadoAnterior}, Nuevo estado: {NuevoEstado}", 
                procesoLectura.FOL_Estatus, request.Dto.Estado_Lectura);
            
            procesoLectura.FOL_Estatus = request.Dto.Estado_Lectura ?? 0;
            var resultado = _procesoLecturasRepository.Update(procesoLectura);
            
            _logger.Debug("Resultado de actualización en repositorio: {Resultado}", resultado);

            if (!resultado)
            {
                _logger.Warning("No se pudo actualizar el estatus del proceso de lectura: {ID_Lectura}", request.Dto.ID_Lectura);
                return new ResultDto { Success = false, Message = "No se pudo actualizar el estatus del proceso de lectura" };
            }

            return new ResultDto { Success = true };
        }

        /// <summary>
        /// Actualiza el control de baliza (luces y avisador acústico).
        /// </summary>
        /// <param name="request">Comando con los datos de control de baliza.</param>
        /// <param name="procesoLectura">Proceso de lectura asociado.</param>
        /// <returns>Resultado de la actualización de baliza.</returns>
        private async Task<ResultDto> UpdateControlBaliza(UpdateProcesoLecturaEstatusCommand request, RFID_FOLIO_LECTURAS procesoLectura)
        {
            bool requiereBaliza =
                (request.Dto.Avisador_Acustico.HasValue && request.Dto.Avisador_Acustico.Value >= -1) ||
                (request.Dto.Ambar.HasValue && request.Dto.Ambar.Value >= -1) ||
                (request.Dto.Rojo.HasValue && request.Dto.Rojo.Value >= -1) ||
                (request.Dto.Verde.HasValue && request.Dto.Verde.Value >= -1) ||
                (request.Dto.Azul.HasValue && request.Dto.Azul.Value >= -1);

            _logger.Debug("PermisoBaliza: {PermisoBaliza}, RequiereBaliza: {RequiereBaliza}", procesoLectura.FOL_ControlBaliza, requiereBaliza);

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

            if (!procesoLectura.FOL_ControlBaliza)
            {
                _logger.Warning("No se pudo comprobar el estatus de la baliza de control para el ID: {ID_Lectura}. PermisoBaliza: {PermisoBaliza}, RequiereBaliza: {RequiereBaliza}", 
                    request.Dto.ID_Lectura, procesoLectura.FOL_ControlBaliza, requiereBaliza);
                return new ResultDto { Success = false, Message = "No se cuenta con la baliza de control" };
            }

            var resultado = await _mqttService.NotificarControlBalizaAsync(controlBalizaDto, procesoLectura);
            return resultado 
                ? new ResultDto { Success = true, Message = "Baliza actualizada correctamente" }
                : new ResultDto { Success = false, Message = "Error al publicar el control de baliza" };
        }
    }
}

/*
 * ✅ FASE 2 - PROCESOLECTURAMQTTSERVICE COMPLETADA
 * 
 * IMPLEMENTACIÓN REALIZADA:
 * ✅ 1. Interface IProcesoLecturaMqttService extendida con nuevos métodos
 * ✅ 2. Servicio ProcesoLecturaMqttService implementado con funcionalidades adicionales
 * ✅ 3. CommandHandler refactorizado para usar el servicio MQTT extendido
 * ✅ 4. Métodos duplicados de MQTT removidos del CommandHandler
 * ✅ 5. Constructor actualizado con inyección de dependencias
 * ✅ 6. Lógica de comunicación MQTT centralizada y reutilizable
 * 
 * BENEFICIOS OBTENIDOS:
 * ✅ Servicio MQTT reutilizable para todos los procesos de lectura
 * ✅ Separación de responsabilidades de comunicación MQTT
 * ✅ Código más testable y mantenible
 * ✅ Lógica de MQTT centralizada
 * ✅ Reducción de complejidad en CommandHandler
 * ✅ Reutilización de código MQTT existente
 * 
 * PRÓXIMOS PASOS PARA FASE 2:
 * 1. ProcesoLecturaValidationService
 * 2. ProcesoLecturaStateService
 */