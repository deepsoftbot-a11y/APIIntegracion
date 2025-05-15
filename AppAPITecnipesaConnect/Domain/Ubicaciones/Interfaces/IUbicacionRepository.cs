using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;

namespace AppAPITecnipesaConnect.Domain.Ubicaciones.Interfaces
{
    public interface IUbicacionRepository
    {
        bool ExisteUbicacion(Ubicaciones_mdl ubicacion);
    }
} 