using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Auth;
using AppAPITecnipesaConnect.Infrastructure.Services;
using Serilog;
using System;
using System.Web.Http;

namespace AppAPITecnipesaConnect.Controllers
{
    /// <summary>
    /// Controlador para monitoreo de salud del sistema MQTT
    /// </summary>
    [RoutePrefix("api/mqtt/health")]
    public class MqttHealthController : ApiController
    {
        private readonly IMqttPublisherService _mqttPublisherService;
        private readonly ILogger _logger;

        public MqttHealthController(IMqttPublisherService mqttPublisherService)
        {
            _mqttPublisherService = mqttPublisherService;
            _logger = Log.ForContext<MqttHealthController>();
        }

        /// <summary>
        /// Obtiene el estado de salud del sistema MQTT
        /// </summary>
        /// <returns>Estado de salud del MQTT</returns>
        /// <response code="200">Estado obtenido exitosamente</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpGet]
        [Route("status")]
        [AllowAnonymous]
        public IHttpActionResult GetHealthStatus()
        {
            try
            {
                if (!(_mqttPublisherService is MqttPublisherService publisherService))
                {
                    return Ok(new
                    {
                        status = "unknown",
                        message = "Servicio MQTT no disponible para health check"
                    });
                }

                var isConnected = publisherService.IsConnected;
                var circuitState = publisherService.GetCircuitState();

                var healthStatus = new
                {
                    status = isConnected && circuitState == CircuitState.Closed ? "healthy" : "degraded",
                    mqtt_connected = isConnected,
                    circuit_breaker_state = circuitState.ToString().ToLower(),
                    timestamp = DateTime.UtcNow.ToString("o")
                };

                _logger.Information("Health check solicitado - Estado: {Status}, Conectado: {Connected}, Circuit: {Circuit}",
                    healthStatus.status, isConnected, circuitState);

                return Ok(healthStatus);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener estado de salud MQTT");
                return InternalServerError(ex);
            }
        }

        /// <summary>
        /// Resetea manualmente el circuit breaker MQTT
        /// </summary>
        /// <returns>Resultado de la operación</returns>
        /// <response code="200">Circuit breaker reseteado exitosamente</response>
        /// <response code="401">No autorizado</response>
        /// <response code="500">Error interno del servidor</response>
        [HttpPost]
        [Route("reset-circuit-breaker")]
        [JwtAuthorizationFilter]
        public IHttpActionResult ResetCircuitBreaker()
        {
            try
            {
                if (!(_mqttPublisherService is MqttPublisherService publisherService))
                {
                    return BadRequest("Servicio MQTT no soporta reset de circuit breaker");
                }

                publisherService.ResetCircuitBreakerAsync().Wait();

                _logger.Warning("Circuit Breaker reseteado manualmente por el usuario: {User}",
                    UserHelper.GetCurrentUserId(this));

                return Ok(new
                {
                    message = "Circuit Breaker reseteado exitosamente",
                    timestamp = DateTime.UtcNow.ToString("o")
                });
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al resetear circuit breaker");
                return InternalServerError(ex);
            }
        }
    }
}
