using AppAPITecnipesaConnect.Domain.Lecturas.Interfaces;
using Serilog;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Infrastructure.Services
{
    public class LecturasHttpReporter : ILecturasHttpReporter
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger = Log.ForContext<LecturasHttpReporter>();

        public LecturasHttpReporter(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task ReportarAsync<T>(string url, string folio, T payload)
        {
            try
            {
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(url, content).ConfigureAwait(false);

                if (response.IsSuccessStatusCode)
                    _logger.Information("Payload reportado a {Url} para Folio: {Folio}. Status: {Status}",
                        url, folio, (int)response.StatusCode);
                else
                    _logger.Warning("Respuesta no exitosa al reportar payload. Url: {Url}, Folio: {Folio}, Status: {Status}",
                        url, folio, (int)response.StatusCode);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al reportar payload a {Url} para Folio: {Folio}", url, folio);
            }
        }
    }
}
