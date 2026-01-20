using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Mapper;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Collections.Generic;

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
                var zonas = _zonaRepository.GetAll();

                if (zonas == null)
                {
                    _logger.Warning("No se encontraron zonas en la base de datos");
                    throw new Exception("No se encontraron ubicaciones.");
                }

                var zonasMapeadas = _mapZonas.CombinarLista(zonas);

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