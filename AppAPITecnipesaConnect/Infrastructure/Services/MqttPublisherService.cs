using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using Serilog;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    /// <summary>
    /// Servicio optimizado de publicación MQTT con pooling, circuit breaker y timeouts
    /// </summary>
    public class MqttPublisherService : IMqttPublisherService, IDisposable
    {
        private readonly ILogger _logger;
        private readonly MqttClientPool _clientPool;
        private readonly MqttCircuitBreaker _circuitBreaker;
        private readonly int _publishTimeoutSeconds;
        private bool _disposed = false;

        /// <summary>
        /// Inicializa una nueva instancia optimizada de <see cref="MqttPublisherService"/>.
        /// </summary>
        /// <param name="logger">Logger de la aplicación.</param>
        /// <param name="host">Host del servidor MQTT.</param>
        /// <param name="port">Puerto del servidor MQTT.</param>
        /// <param name="user">Usuario para autenticación MQTT.</param>
        /// <param name="password">Contraseña para autenticación MQTT.</param>
        /// <param name="connectionTimeoutSeconds">Timeout de conexión en segundos (default: 10)</param>
        /// <param name="publishTimeoutSeconds">Timeout de publicación en segundos (default: 5)</param>
        /// <param name="useWebSocket">Usar WebSocket en lugar de TCP (default: false)</param>
        /// <param name="circuitBreakerFailureThreshold">Umbral de fallos para abrir el circuit breaker (default: 5)</param>
        public MqttPublisherService(
            ILogger logger,
            string host,
            int port,
            string user,
            string password,
            int connectionTimeoutSeconds = 10,
            int publishTimeoutSeconds = 5,
            bool useWebSocket = false,
            int circuitBreakerFailureThreshold = 5)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _publishTimeoutSeconds = publishTimeoutSeconds;

            // Inicializar el pool de clientes MQTT con reconexión automática
            _clientPool = new MqttClientPool(
                _logger,
                host,
                port,
                user,
                password,
                connectionTimeoutSeconds,
                useWebSocket);

            // Inicializar el circuit breaker
            _circuitBreaker = new MqttCircuitBreaker(
                _logger,
                failureThreshold: circuitBreakerFailureThreshold,
                openTimeoutSeconds: 60,
                halfOpenTimeoutSeconds: 30);

            _logger.Information("MqttPublisherService inicializado con optimizaciones - Host: {Host}:{Port}, UseWebSocket: {UseWebSocket}, CircuitBreaker: Enabled",
                host, port, useWebSocket);
        }

        /// <summary>
        /// Publica un mensaje en un tópico MQTT de forma optimizada con pooling y circuit breaker.
        /// </summary>
        /// <typeparam name="T">Tipo del payload.</typeparam>
        /// <param name="topic">Tópico de destino.</param>
        /// <param name="payload">Mensaje a publicar.</param>
        /// <returns>True si la publicación fue exitosa, false en caso contrario.</returns>
        public async Task<bool> PublishAsync<T>(string topic, T payload)
        {
            if (_disposed)
            {
                _logger.Warning("Intento de publicar en servicio MQTT disposed");
                return false;
            }

            string serializedPayload = string.Empty;
            try
            {
                serializedPayload = JsonSerializer.Serialize(payload);
                _logger.Debug("Publicando mensaje en topic {Topic} (Circuit State: {State})",
                    topic, _circuitBreaker.State);

                // Ejecutar con circuit breaker y timeout
                var result = await _circuitBreaker.ExecuteAsync(async () =>
                {
                    using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(_publishTimeoutSeconds)))
                    {
                        var published = await _clientPool.PublishAsync(
                            topic,
                            serializedPayload,
                            MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce,
                            false,
                            cts.Token);

                        if (!published)
                        {
                            throw new Exception("Publicación MQTT falló");
                        }

                        return published;
                    }
                });

                _logger.Information("Mensaje publicado exitosamente en MQTT: {Topic}", topic);
                return result;
            }
            catch (CircuitBreakerOpenException cbEx)
            {
                _logger.Warning(cbEx, "Circuit Breaker abierto. No se intentó publicar en topic: {Topic}", topic);
                return false;
            }
            catch (OperationCanceledException)
            {
                _logger.Warning("Timeout al publicar en topic {Topic} después de {Timeout}s",
                    topic, _publishTimeoutSeconds);
                return false;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error publicando en MQTT. Topic: {Topic}, Payload: {Payload}",
                    topic, serializedPayload);
                return false;
            }
        }

        /// <summary>
        /// Verifica el estado de la conexión MQTT
        /// </summary>
        public bool IsConnected => _clientPool?.IsConnected ?? false;

        /// <summary>
        /// Obtiene el estado del circuit breaker
        /// </summary>
        public CircuitState GetCircuitState() => _circuitBreaker.State;

        /// <summary>
        /// Resetea manualmente el circuit breaker
        /// </summary>
        public async Task ResetCircuitBreakerAsync()
        {
            await _circuitBreaker.ResetAsync();
            _logger.Information("Circuit Breaker reseteado manualmente");
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _clientPool?.Dispose();
            _logger.Information("MqttPublisherService disposed correctamente");
        }
    }
}
