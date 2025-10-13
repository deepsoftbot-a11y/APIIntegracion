using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    /// <summary>
    /// Servicio de monitoreo de salud del sistema MQTT
    /// </summary>
    public class MqttHealthCheckService : IDisposable
    {
        private readonly ILogger _logger;
        private readonly MqttClientPool _clientPool;
        private readonly MqttCircuitBreaker _circuitBreaker;
        private readonly Timer _healthCheckTimer;
        private bool _disposed = false;

        public MqttHealthCheckService(
            ILogger logger,
            MqttClientPool clientPool,
            MqttCircuitBreaker circuitBreaker,
            int healthCheckIntervalSeconds = 30)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _clientPool = clientPool ?? throw new ArgumentNullException(nameof(clientPool));
            _circuitBreaker = circuitBreaker ?? throw new ArgumentNullException(nameof(circuitBreaker));

            // Configurar timer para health checks periódicos
            _healthCheckTimer = new Timer(
                async _ => await PerformHealthCheckAsync(),
                null,
                TimeSpan.FromSeconds(5), // Primera ejecución después de 5 segundos
                TimeSpan.FromSeconds(healthCheckIntervalSeconds));

            _logger.Information("MqttHealthCheckService inicializado. Health checks cada {Interval}s", healthCheckIntervalSeconds);
        }

        private async Task PerformHealthCheckAsync()
        {
            if (_disposed) return;

            try
            {
                var healthStatus = GetHealthStatus();

                if (healthStatus.IsHealthy)
                {
                    _logger.Debug("MQTT Health Check: SALUDABLE - Conexión: {Connected}, Circuit: {Circuit}",
                        healthStatus.IsConnected, healthStatus.CircuitState);
                }
                else
                {
                    _logger.Warning("MQTT Health Check: DEGRADADO - Conexión: {Connected}, Circuit: {Circuit}, Fallos: {Failures}",
                        healthStatus.IsConnected, healthStatus.CircuitState, healthStatus.ConsecutiveFailures);

                    // Si el circuit breaker está abierto por mucho tiempo, intentar reset
                    if (healthStatus.CircuitState == CircuitState.Open && healthStatus.ConsecutiveFailures > 10)
                    {
                        _logger.Warning("Circuit Breaker abierto con {Failures} fallos. Considerando reset manual...",
                            healthStatus.ConsecutiveFailures);
                    }
                }

                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error ejecutando health check de MQTT");
            }
        }

        /// <summary>
        /// Obtiene el estado de salud actual del sistema MQTT
        /// </summary>
        public MqttHealthStatus GetHealthStatus()
        {
            return new MqttHealthStatus
            {
                IsConnected = _clientPool?.IsConnected ?? false,
                CircuitState = _circuitBreaker?.State ?? CircuitState.Closed,
                ConsecutiveFailures = _circuitBreaker?.ConsecutiveFailures ?? 0,
                Timestamp = DateTime.UtcNow
            };
        }

        /// <summary>
        /// Obtiene métricas de salud en formato JSON-friendly
        /// </summary>
        public object GetHealthMetrics()
        {
            var status = GetHealthStatus();
            return new
            {
                status = status.IsHealthy ? "healthy" : "degraded",
                mqtt_connected = status.IsConnected,
                circuit_breaker_state = status.CircuitState.ToString().ToLower(),
                consecutive_failures = status.ConsecutiveFailures,
                timestamp = status.Timestamp.ToString("o")
            };
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _healthCheckTimer?.Dispose();
            _logger.Information("MqttHealthCheckService disposed correctamente");
        }
    }

    /// <summary>
    /// Estado de salud del sistema MQTT
    /// </summary>
    public class MqttHealthStatus
    {
        public bool IsConnected { get; set; }
        public CircuitState CircuitState { get; set; }
        public int ConsecutiveFailures { get; set; }
        public DateTime Timestamp { get; set; }

        public bool IsHealthy =>
            IsConnected &&
            CircuitState == CircuitState.Closed &&
            ConsecutiveFailures == 0;
    }
}
