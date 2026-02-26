using AppAPITecnipesaConnect.Domain.Lector.Interfaces;
using AppAPITecnipesaConnect.Domain.Lecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Application.Lecturas
{
    /// <summary>
    /// Publica el evento "lecturas persistidas":
    /// obtiene el endpoint del lector directamente por HostName, mapea las lecturas
    /// al DTO correspondiente y los reporta por HTTP de forma asíncrona.
    /// La consulta a BD ocurre de forma síncrona (dentro del scope de la solicitud);
    /// solo el POST HTTP se ejecuta en background para no bloquear la respuesta.
    /// </summary>
    public class LecturasPersistadasNotifier
    {
        private readonly ILectorRepository _lectorRepository;
        private readonly ILecturasHttpReporter _httpReporter;
        private readonly ILogger _logger = Log.ForContext<LecturasPersistadasNotifier>();

        public LecturasPersistadasNotifier(
            ILectorRepository lectorRepository,
            ILecturasHttpReporter httpReporter)
        {
            _lectorRepository = lectorRepository;
            _httpReporter = httpReporter;
        }

        public void Notify(string folio, string instalacion, string almacen, string zona, List<RFID_LECTURAS_AG> lecturasCatalogo, List<RFID_LECTURAS> lecturasTag)
        {
            try
            {
                // 1. Determinar qué lista tiene datos
                var hasCatalogo = lecturasCatalogo != null && lecturasCatalogo.Any();
                var hasTags = lecturasTag != null && lecturasTag.Any();

                if (!hasCatalogo && !hasTags)
                {
                    _logger.Information("Sin lecturas para Folio: {Folio}. No se reporta payload.", folio);
                    return;
                }

                // 2. Extraer HostName
                var hostName = hasCatalogo
                    ? lecturasCatalogo.First().LAG_MacAddress
                    : lecturasTag.First().LEC_Mac;

                if (string.IsNullOrEmpty(hostName))
                {
                    _logger.Warning("HostName vacío para Folio: {Folio}. No se puede obtener endpoint.", folio);
                    return;
                }

                _logger.Information("HostName obtenido: {HostName} para Folio: {Folio}", hostName, folio);

                // 3. Obtener lector directamente por HostName (síncrono, scope de solicitud activo)
                var lector = _lectorRepository.GetByHostName(hostName);

                if (lector == null || string.IsNullOrEmpty(lector.LEC_EndPoint))
                {
                    _logger.Information("Sin endpoint configurado para HostName: {HostName}, Folio: {Folio}. No se reporta payload.", hostName, folio);
                    return;
                }

                _logger.Information("Endpoint encontrado: {Url} para Folio: {Folio}", lector.LEC_EndPoint, folio);

                // 4. Mapear al DTO y disparar fire-and-forget con tipo concreto
                if (hasCatalogo)
                {
                    var dto = new ReporteProductoDto
                    {
                        ID_Lectura = folio,
                        Instalacion = instalacion,
                        Almacen = almacen,
                        Zona = zona,
                        Fecha_Registro = lecturasCatalogo.First().LAG_fechar?.ToString("yyyy-MM-dd HH:mm:ss"),
                        Lista = lecturasCatalogo.Select(l => new productoEnv
                        {
                            Cantidad = l.LAG_cantidad,
                            Producto = l.LAG_articuloclave,
                            Descripcion = l.LAG_descripcion,
                            Lote = l.LAG_lote,
                            CAD = l.LAG_fechacaducidad?.ToString("yyyy-MM-dd"),
                            NS = l.LAG_ns,
                            Dato1 = l.LAG_Dato3,
                            Dato2 = l.LAG_Dato4,
                            Tipo_Proceso = int.TryParse(l.LAG_es, out var tp) ? tp : 0,
                            Validacion = true
                        }).ToList()
                    };
                    FireAndForget(folio, lector.LEC_EndPoint, dto);
                }
                else
                {
                    var dto = new ReporteTagsDto
                    {
                        ID_Lectura = folio,
                        Instalacion = instalacion,
                        Almacen = almacen,
                        Zona = zona,
                        Reader_name = lector.LEC_HostName ?? hostName,
                        Mac_address = hostName,
                        Tag_Reads = lecturasTag.Select(t => new TagEnv
                        {
                            Tid = t.LEC_Tid,
                            Epc = t.LEC_Epc,
                            Rssi = "0.0",
                            Puerto = t.LEC_Puerto ?? 0,
                            Now = t.LEC_FechaRegistro.ToString(),
                            FirstSeenSector = 0,
                            LastSeenSector = 0
                        }).ToList()
                    };
                    FireAndForget(folio, lector.LEC_EndPoint, dto);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al notificar lecturas persistidas para Folio: {Folio}", folio);
            }
        }

        private void FireAndForget<T>(string folio, string url, T payload)
        {
            Task.Run(async () =>
                await _httpReporter.ReportarAsync(url, folio, payload).ConfigureAwait(false)
            ).ContinueWith(
                t => _logger.Error(t.Exception?.GetBaseException(), "Error inesperado en notificación background. Folio: {Folio}", folio),
                TaskContinuationOptions.OnlyOnFaulted);
        }
    }
}
