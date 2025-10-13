using MQTTnet;
using MQTTnet.Client;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    /// <summary>
    /// Pool de cliente MQTT singleton con reconexión automática
    /// </summary>
    public class MqttClientPool : IDisposable
    {
        private readonly ILogger _logger;
        private readonly IMqttClient _mqttClient;
        private readonly MqttClientOptions _options;
        private readonly SemaphoreSlim _connectionLock = new SemaphoreSlim(1, 1);
        private readonly Timer _reconnectTimer;
        private bool _disposed = false;
        private DateTime _lastReconnectAttempt = DateTime.MinValue;
        private readonly TimeSpan _reconnectInterval = TimeSpan.FromSeconds(30);

        public bool IsConnected => _mqttClient?.IsConnected ?? false;

        public MqttClientPool(
            ILogger logger,
            string host,
            int port,
            string user,
            string password,
            int connectionTimeoutSeconds = 10,
            bool useWebSocket = false)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));

            _logger.Information("Inicializando MqttClientPool - Host: {Host}, Port: {Port}, UseWebSocket: {UseWebSocket}",
                host, port, useWebSocket);

            var factory = new MqttFactory();
            _mqttClient = factory.CreateMqttClient();

            // Configurar opciones de conexión
            var optionsBuilder = new MqttClientOptionsBuilder()
                .WithClientId($"TecnipesaConnect_{Guid.NewGuid():N}")
                .WithCleanSession(true)
                .WithKeepAlivePeriod(TimeSpan.FromSeconds(60))
                .WithTimeout(TimeSpan.FromSeconds(connectionTimeoutSeconds));

            if (useWebSocket)
            {
                optionsBuilder.WithWebSocketServer($"{host}:{port}");
            }
            else
            {
                optionsBuilder.WithTcpServer(host, port);
            }

            if (!string.IsNullOrEmpty(user))
            {
                optionsBuilder.WithCredentials(user, password);
            }

            _options = optionsBuilder.Build();

            // Configurar eventos de desconexión
            _mqttClient.DisconnectedAsync += OnDisconnectedAsync;
            _mqttClient.ConnectedAsync += OnConnectedAsync;

            // Timer para intentos de reconexión periódicos
            _reconnectTimer = new Timer(async _ => await TryReconnectAsync(), null, TimeSpan.Zero, _reconnectInterval);
        }

        private async Task OnConnectedAsync(MqttClientConnectedEventArgs args)
        {
            _logger.Information("Cliente MQTT conectado exitosamente");
            await Task.CompletedTask;
        }

        private async Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs args)
        {
            if (_disposed) return;

            _logger.Warning("Cliente MQTT desconectado. Razón: {Reason}", args.Reason);

            // Intentar reconectar después de un pequeño delay
            await Task.Delay(5000);
            await TryReconnectAsync();
        }

        private async Task TryReconnectAsync()
        {
            if (_disposed || _mqttClient.IsConnected)
                return;

            // Throttling de intentos de reconexión
            if (DateTime.UtcNow - _lastReconnectAttempt < TimeSpan.FromSeconds(5))
                return;

            await _connectionLock.WaitAsync();
            try
            {
                if (_mqttClient.IsConnected)
                    return;

                _lastReconnectAttempt = DateTime.UtcNow;
                _logger.Debug("Intentando reconectar al broker MQTT...");

                await _mqttClient.ConnectAsync(_options);

                _logger.Information("Reconexión al broker MQTT exitosa");
            }
            catch (Exception ex)
            {
                _logger.Warning(ex, "Fallo al reconectar al broker MQTT. Se reintentará automáticamente.");
            }
            finally
            {
                _connectionLock.Release();
            }
        }

        public async Task<bool> EnsureConnectedAsync(CancellationToken cancellationToken = default)
        {
            if (_mqttClient.IsConnected)
                return true;

            await _connectionLock.WaitAsync(cancellationToken);
            try
            {
                if (_mqttClient.IsConnected)
                    return true;

                _logger.Debug("Conectando al broker MQTT...");
                await _mqttClient.ConnectAsync(_options, cancellationToken);
                _logger.Information("Conectado al broker MQTT exitosamente");

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al conectar con el broker MQTT");
                return false;
            }
            finally
            {
                _connectionLock.Release();
            }
        }

        public async Task<bool> PublishAsync(
            string topic,
            string payload,
            MQTTnet.Protocol.MqttQualityOfServiceLevel qos = MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce,
            bool retain = false,
            CancellationToken cancellationToken = default)
        {
            if (!await EnsureConnectedAsync(cancellationToken))
            {
                _logger.Warning("No se pudo conectar al broker MQTT para publicar en topic: {Topic}", topic);
                return false;
            }

            try
            {
                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(payload)
                    .WithQualityOfServiceLevel(qos)
                    .WithRetainFlag(retain)
                    .Build();

                var result = await _mqttClient.PublishAsync(message, cancellationToken);

                if (result.IsSuccess)
                {
                    _logger.Debug("Mensaje publicado exitosamente en topic: {Topic}", topic);
                    return true;
                }
                else
                {
                    _logger.Warning("Fallo al publicar mensaje en topic: {Topic}. Reason: {Reason}",
                        topic, result.ReasonString);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al publicar mensaje en topic: {Topic}", topic);
                return false;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;

            _disposed = true;
            _reconnectTimer?.Dispose();
            _connectionLock?.Dispose();

            try
            {
                if (_mqttClient?.IsConnected == true)
                {
                    _mqttClient.DisconnectAsync().GetAwaiter().GetResult();
                }
                _mqttClient?.Dispose();
                _logger.Information("MqttClientPool disposed correctamente");
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al disposed MqttClientPool");
            }
        }
    }
}
