using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;

namespace AppAPITecnipesaConnect.Domain.Lector.Interfaces
{
    public interface ILectorRepository
    {
        RFID_LECTOR GetByHostName(string hostName);
    }
}
