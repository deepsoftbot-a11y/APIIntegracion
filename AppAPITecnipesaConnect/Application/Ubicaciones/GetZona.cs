using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Mapper;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Applicacion.Ubicaciones
{
    public class GetZona
    {
        private readonly ITRepository<RFID_ZONA> _zonaRepository;
        private readonly MapZonas _mapZonas;
        private readonly ILogger _logger = Log.ForContext<GetZona>();

        public GetZona(ITRepository<RFID_ZONA> zonaRepository, MapZonas mapZonas)
        {
            _zonaRepository = zonaRepository;
            _mapZonas = mapZonas;
        }

        public List<Ubicaciones_mdl> AllZonas()
        {
            try
            {
                _logger.Information("Iniciando obtención de todas las zonas desde la base de datos");
                
                var zonas = _zonaRepository.GetAll();

                if (zonas == null)
                {
                    _logger.Warning("No se encontraron zonas en la base de datos");
                    throw new Exception("No se encontraron ubicaciones.");
                }

                _logger.Debug("Obtenidas {Cantidad} zonas de la base de datos", zonas?.Count ?? 0);
                
                var zonasMapeadas = _mapZonas.CombinarLista(zonas);
                
                _logger.Information("Mapeo completado. Total zonas mapeadas: {Cantidad}", zonasMapeadas?.Count ?? 0);
                return zonasMapeadas;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener y mapear zonas");
                throw;
            }
        }
    }
}