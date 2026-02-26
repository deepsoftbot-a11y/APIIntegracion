using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Interfaces
{
    public interface ILecturasHttpReporter
    {
        Task ReportarAsync<T>(string url, string folio, T payload);
    }
}
