using AppAPITecnipesaConnect.Domain.Mapa.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    public class ProcesoLecturaMqttService : IProcesoLecturaMqttService
    {
        private readonly IMqttPublisherService _mqttPublisherService;
        private readonly IMapaRepository _mapaRepository;
        private readonly ILogger _logger;

        public ProcesoLecturaMqttService(
            IMqttPublisherService mqttPublisherService,
            IMapaRepository mapaRepository)
        {
            _mqttPublisherService = mqttPublisherService;
            _mapaRepository = mapaRepository;
            _logger = Log.ForContext<ProcesoLecturaMqttService>();
        }

        public async Task<bool> NotificarActivacionProcesoAsync(ProcesoLecturaCreateDto procesoDto, string instalacion, string almacen, string zona)
        {
            try
            {
                _logger.Information("Iniciando notificación MQTT para activación del proceso: {Folio}", procesoDto.ID_Lectura);

                var lectores = ObtenerLectoresPorUbicacion(instalacion, almacen, zona);
                
                if (!lectores.Any())
                {
                    _logger.Warning("No se encontraron lectores para la ubicación - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                        instalacion, almacen, zona);
                    return false;
                }

                var resultados = new System.Collections.Generic.List<bool>();
                
                foreach (var mac in lectores)
                {
                    var resultado = await PublicarMensajeLector(mac, procesoDto.ID_Lectura);
                    resultados.Add(resultado);
                }
                
                var todosExitosos = resultados.All(r => r);
                
                if (todosExitosos)
                {
                    _logger.Information("Notificación MQTT completada exitosamente para el proceso: {Folio}", procesoDto.ID_Lectura);
                }
                else
                {
                    _logger.Warning("Algunas notificaciones MQTT fallaron para el proceso: {Folio}. Exitosas: {Exitosas}/{Total}", 
                        procesoDto.ID_Lectura, resultados.Count(r => r), resultados.Count);
                }
                
                return todosExitosos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al notificar activación del proceso {Folio}", procesoDto.ID_Lectura);
                return false;
            }
        }

        public async Task<bool> NotificarDesactivacionProcesoAsync(string folio, string instalacion, string almacen, string zona)
        {
            try
            {
                _logger.Information("Iniciando notificación MQTT para desactivación del proceso: {Folio}", folio);

                var lectores = ObtenerLectoresPorUbicacion(instalacion, almacen, zona);
                
                if (!lectores.Any())
                {
                    _logger.Warning("No se encontraron lectores para la ubicación - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                        instalacion, almacen, zona);
                    return false;
                }

                var resultados = new System.Collections.Generic.List<bool>();
                
                foreach (var mac in lectores)
                {
                    var resultado = await PublicarMensajeDesactivacion(mac, folio);
                    resultados.Add(resultado);
                }
                
                var todosExitosos = resultados.All(r => r);
                
                if (todosExitosos)
                {
                    _logger.Information("Notificación MQTT de desactivación completada exitosamente para el proceso: {Folio}", folio);
                }
                else
                {
                    _logger.Warning("Algunas notificaciones MQTT de desactivación fallaron para el proceso: {Folio}. Exitosas: {Exitosas}/{Total}", 
                        folio, resultados.Count(r => r), resultados.Count);
                }
                
                return todosExitosos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al notificar desactivación del proceso {Folio}", folio);
                return false;
            }
        }

        private System.Collections.Generic.List<string> ObtenerLectoresPorUbicacion(string instalacion, string almacen, string zona)
        {
            try
            {
                var mapaUbicacion = _mapaRepository.getByUbicacion(instalacion, almacen, zona);
                var macAddresses = mapaUbicacion
                    .Select(y => y.RFID_LECTOR.LEC_MAC)
                    .Distinct()
                    .ToList();

                _logger.Debug("Obtenidas {Count} direcciones MAC para ubicación - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    macAddresses.Count, instalacion, almacen, zona);

                return macAddresses;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener lectores para ubicación - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    instalacion, almacen, zona);
                return new System.Collections.Generic.List<string>();
            }
        }

        private async Task<bool> PublicarMensajeLector(string macAddress, string folio)
        {
            try
            {
                var reader = CrearReaderDto(macAddress);
                var topic = $"{macAddress}/InfoProcess";

                _logger.Debug("Intentando publicar en MQTT: {Topic}, Payload: {@Payload}", topic, reader);

                var publicado = await _mqttPublisherService.PublishAsync(topic, reader);

                _logger.Debug("Resultado de publicación MQTT: {Publicado} MAC: {MacAddress} Folio: {Folio}", publicado, macAddress, folio);

                return publicado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al publicar mensaje MQTT para MAC: {MacAddress}, Folio: {Folio}", macAddress, folio);
                return false;
            }
        }

        private async Task<bool> PublicarMensajeDesactivacion(string macAddress, string folio)
        {
            try
            {
                var reader = CrearReaderDto(macAddress);
                var topic = $"{macAddress}/InfoProcess";

                _logger.Debug("Intentando publicar desactivación en MQTT: {Topic}, Payload: {@Payload}", topic, reader);

                var publicado = await _mqttPublisherService.PublishAsync(topic, reader);

                _logger.Debug("Resultado de publicación MQTT de desactivación: {Publicado} MAC: {MacAddress} Folio: {Folio}", publicado, macAddress, folio);

                return publicado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al publicar mensaje MQTT de desactivación para MAC: {MacAddress}, Folio: {Folio}", macAddress, folio);
                return false;
            }
        }

        private ReaderDto CrearReaderDto(string macAddress)
        {
            return new ReaderDto
            {
                macaddress = macAddress,
                ip = "",
                port = 1
            };
        }

        public async Task<bool> NotificarActualizacionProcesoAsync(RFID_FOLIO_LECTURAS proceso)
        {
            try
            {
                _logger.Information("Iniciando notificación MQTT para actualización del proceso: {Folio}", proceso.FOL_Folio);

                var lectores = ObtenerLectoresPorUbicacion(proceso.INS_Clave, proceso.ALM_Clave, proceso.ZON_Clave);
                
                if (!lectores.Any())
                {
                    _logger.Warning("No se encontraron lectores para la ubicación del proceso {Folio} - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                        proceso.FOL_Folio, proceso.INS_Clave, proceso.ALM_Clave, proceso.ZON_Clave);
                    return false;
                }

                var resultados = new System.Collections.Generic.List<bool>();
                
                foreach (var mac in lectores)
                {
                    var resultado = await PublicarMensajeLector(mac, proceso.FOL_Folio);
                    resultados.Add(resultado);
                }
                
                var todosExitosos = resultados.All(r => r);
                
                if (todosExitosos)
                {
                    _logger.Information("Notificación MQTT de actualización completada exitosamente para el proceso: {Folio}", proceso.FOL_Folio);
                }
                else
                {
                    _logger.Warning("Algunas notificaciones MQTT de actualización fallaron para el proceso: {Folio}. Exitosas: {Exitosas}/{Total}", 
                        proceso.FOL_Folio, resultados.Count(r => r), resultados.Count);
                }
                
                return todosExitosos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al notificar actualización del proceso {Folio}", proceso.FOL_Folio);
                return false;
            }
        }

        public async Task<bool> NotificarControlBalizaAsync(ControlBalizaDto controlBaliza, RFID_FOLIO_LECTURAS proceso)
        {
            try
            {
                _logger.Information("Iniciando notificación MQTT para control de baliza del proceso: {Folio}", proceso.FOL_Folio);

                var lectores = ObtenerLectoresPorUbicacion(proceso.INS_Clave, proceso.ALM_Clave, proceso.ZON_Clave);
                
                if (!lectores.Any())
                {
                    _logger.Warning("No se encontraron lectores para la ubicación del proceso {Folio} - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                        proceso.FOL_Folio, proceso.INS_Clave, proceso.ALM_Clave, proceso.ZON_Clave);
                    return false;
                }

                var resultados = new System.Collections.Generic.List<bool>();
                
                foreach (var mac in lectores)
                {
                    var resultado = await PublicarMensajeControlBaliza(mac, controlBaliza);
                    resultados.Add(resultado);
                }
                
                var todosExitosos = resultados.All(r => r);
                
                if (todosExitosos)
                {
                    _logger.Information("Notificación MQTT de control de baliza completada exitosamente para el proceso: {Folio}", proceso.FOL_Folio);
                }
                else
                {
                    _logger.Warning("Algunas notificaciones MQTT de control de baliza fallaron para el proceso: {Folio}. Exitosas: {Exitosas}/{Total}", 
                        proceso.FOL_Folio, resultados.Count(r => r), resultados.Count);
                }
                
                return todosExitosos;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al notificar control de baliza del proceso {Folio}", proceso.FOL_Folio);
                return false;
            }
        }

        private async Task<bool> PublicarMensajeControlBaliza(string macAddress, ControlBalizaDto controlBaliza)
        {
            try
            {
                var topic = $"{macAddress}/Lights";

                _logger.Debug("Intentando publicar control de baliza en MQTT: {Topic}, Payload: {@Payload}", topic, controlBaliza);

                var publicado = await _mqttPublisherService.PublishAsync(topic, controlBaliza);

                _logger.Debug("Resultado de publicación MQTT de control de baliza: {Publicado} MAC: {MacAddress}", publicado, macAddress);

                return publicado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al publicar mensaje MQTT de control de baliza para MAC: {MacAddress}", macAddress);
                return false;
            }
        }
    }
} 