using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces
{
    public interface IMqttPublisherService
    {
        Task<bool> PublishAsync<T>(string topic, T payload);
    }
} 