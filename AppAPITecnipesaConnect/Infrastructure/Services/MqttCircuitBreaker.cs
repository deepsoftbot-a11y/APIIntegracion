using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    /// <summary>
    /// Circuit Breaker para proteger el sistema de fallos en cascada del broker MQTT
    /// </summary>
    public class MqttCircuitBreaker
    {
        private readonly ILogger _logger;
        private readonly int _failureThreshold;
        private readonly TimeSpan _openTimeout;
        private readonly TimeSpan _halfOpenTimeout;

        private int _consecutiveFailures = 0;
        private DateTime _lastFailureTime = DateTime.MinValue;
        private CircuitState _state = CircuitState.Closed;
        private readonly SemaphoreSlim _stateLock = new SemaphoreSlim(1, 1);

        public CircuitState State => _state;
        public int ConsecutiveFailures => _consecutiveFailures;

        public MqttCircuitBreaker(
            ILogger logger,
            int failureThreshold = 5,
            int openTimeoutSeconds = 60,
            int halfOpenTimeoutSeconds = 30)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _failureThreshold = failureThreshold;
            _openTimeout = TimeSpan.FromSeconds(openTimeoutSeconds);
            _halfOpenTimeout = TimeSpan.FromSeconds(halfOpenTimeoutSeconds);
        }

        public async Task<T> ExecuteAsync<T>(
            Func<Task<T>> action,
            CancellationToken cancellationToken = default)
        {
            await _stateLock.WaitAsync(cancellationToken);
            try
            {
                // Verificar y actualizar el estado del circuit breaker
                UpdateCircuitState();

                if (_state == CircuitState.Open)
                {
                    _logger.Warning("Circuit Breaker está ABIERTO. Rechazando operación MQTT.");
                    throw new CircuitBreakerOpenException(
                        $"El Circuit Breaker está abierto. Fallos consecutivos: {_consecutiveFailures}");
                }

                if (_state == CircuitState.HalfOpen)
                {
                    _logger.Information("Circuit Breaker en HALF-OPEN. Intentando operación de prueba...");
                }
            }
            finally
            {
                _stateLock.Release();
            }

            try
            {
                var result = await action();
                await OnSuccessAsync();
                return result;
            }
            catch (Exception ex)
            {
                await OnFailureAsync(ex);
                throw;
            }
        }

        private void UpdateCircuitState()
        {
            if (_state == CircuitState.Open)
            {
                // Verificar si debe pasar a Half-Open
                if (DateTime.UtcNow - _lastFailureTime >= _openTimeout)
                {
                    _state = CircuitState.HalfOpen;
                    _logger.Information("Circuit Breaker cambiado a HALF-OPEN después de timeout");
                }
            }
            else if (_state == CircuitState.HalfOpen)
            {
                // Verificar si debe cerrarse por timeout sin intentos
                if (DateTime.UtcNow - _lastFailureTime >= _halfOpenTimeout)
                {
                    _state = CircuitState.Closed;
                    _consecutiveFailures = 0;
                    _logger.Information("Circuit Breaker CERRADO después de timeout en Half-Open");
                }
            }
        }

        private async Task OnSuccessAsync()
        {
            await _stateLock.WaitAsync();
            try
            {
                if (_state == CircuitState.HalfOpen)
                {
                    _logger.Information("Operación exitosa en HALF-OPEN. Cerrando Circuit Breaker.");
                }

                _consecutiveFailures = 0;
                _state = CircuitState.Closed;
            }
            finally
            {
                _stateLock.Release();
            }
        }

        private async Task OnFailureAsync(Exception ex)
        {
            await _stateLock.WaitAsync();
            try
            {
                _consecutiveFailures++;
                _lastFailureTime = DateTime.UtcNow;

                _logger.Warning(ex, "Fallo en operación MQTT. Fallos consecutivos: {Count}/{Threshold}",
                    _consecutiveFailures, _failureThreshold);

                if (_consecutiveFailures >= _failureThreshold)
                {
                    _state = CircuitState.Open;
                    _logger.Error("Circuit Breaker ABIERTO después de {Count} fallos consecutivos",
                        _consecutiveFailures);
                }
                else if (_state == CircuitState.HalfOpen)
                {
                    // Si falla en Half-Open, volver a Open
                    _state = CircuitState.Open;
                    _logger.Warning("Circuit Breaker vuelto a OPEN después de fallo en Half-Open");
                }
            }
            finally
            {
                _stateLock.Release();
            }
        }

        public async Task ResetAsync()
        {
            await _stateLock.WaitAsync();
            try
            {
                _consecutiveFailures = 0;
                _state = CircuitState.Closed;
                _lastFailureTime = DateTime.MinValue;
                _logger.Information("Circuit Breaker reseteado manualmente");
            }
            finally
            {
                _stateLock.Release();
            }
        }
    }

    public enum CircuitState
    {
        Closed,    // Normal, permite operaciones
        Open,      // Bloqueado, rechaza operaciones
        HalfOpen   // Prueba, permite una operación de test
    }

    public class CircuitBreakerOpenException : Exception
    {
        public CircuitBreakerOpenException(string message) : base(message) { }
    }
}
