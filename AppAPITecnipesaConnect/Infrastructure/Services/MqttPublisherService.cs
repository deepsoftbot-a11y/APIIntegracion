using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using MQTTnet;
using MQTTnet.Client;
using System.Text.Json;
using Serilog;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    public class MqttPublisherService : IMqttPublisherService
    {
        private readonly ILogger _logger;
        private readonly string _host;
        private readonly int _port;
        private readonly string _user;
        private readonly string _password;

        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="MqttPublisherService"/>.
        /// </summary>
        /// <param name="logger">Logger de la aplicaci�n.</param>
        /// <param name="host">Host del servidor MQTT.</param>
        /// <param name="port">Puerto del servidor MQTT.</param>
        /// <param name="user">Usuario para autenticaci�n MQTT.</param>
        /// <param name="password">Contrase�a para autenticaci�n MQTT.</param>
        public MqttPublisherService(ILogger logger, string host, int port, string user, string password)
        {
            _logger = logger;
            _host = host;
            _port = port;
            _user = user;
            _password = password;
        }

        /// <summary>
        /// Publica un mensaje en un t�pico MQTT.
        /// </summary>
        /// <typeparam name="T">Tipo del payload.</typeparam>
        /// <param name="topic">T�pico de destino.</param>
        /// <param name="payload">Mensaje a publicar.</param>
        /// <returns>True si la publicaci�n fue exitosa, false en caso contrario.</returns>
        public async Task<bool> PublishAsync<T>(string topic, T payload)
        {
            IMqttClient mqttClient = null;
            string serializedPayload = string.Empty;
            try
            {
                _logger.Debug("Iniciando conexión al broker MQTT en {Host}:{Port} con usuario {User}", _host, _port, _user);
                var factory = new MqttFactory();
                mqttClient = factory.CreateMqttClient();

                var options = new MqttClientOptionsBuilder()
                    .WithWebSocketServer($"{_host}:{_port}")
                    .WithCredentials(_user, _password)
                    .Build();

                await mqttClient.ConnectAsync(options);
                _logger.Debug("Conexión exitosa al broker MQTT en {Host}:{Port}", _host, _port);

                serializedPayload = JsonSerializer.Serialize(payload);
                _logger.Debug("Publicando mensaje en topic {Topic} con payload: {Payload}", topic, serializedPayload);

                var message = new MqttApplicationMessageBuilder()
                    .WithTopic(topic)
                    .WithPayload(serializedPayload)
                    .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.ExactlyOnce)
                    .WithRetainFlag(false)
                    .Build();

                await mqttClient.PublishAsync(message);
                _logger.Debug("Mensaje publicado exitosamente en topic {Topic}", topic);

                await mqttClient.DisconnectAsync();
                _logger.Debug("Desconectado del broker MQTT en {Host}:{Port}", _host, _port);

                _logger.Information("Mensaje publicado en MQTT: {Topic}", topic);
                return true;
            }
            catch (System.Exception ex)
            {
                _logger.Error(ex, "Error publicando en MQTT. Topic: {Topic}, Payload: {Payload}, Host: {Host}, Port: {Port}, User: {User}", topic, serializedPayload, _host, _port, _user);
                return false;
            }
            finally
            {
                mqttClient?.Dispose();
            }
        }
    }
} 