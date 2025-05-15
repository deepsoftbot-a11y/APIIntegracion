using AppAPITecnipesaConnect.Domain.Ubicaciones.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Linq;

namespace AppAPITecnipesaConnect.Infrastructure.Ubicaciones
{
    public class UbicacionRepository : IUbicacionRepository
    {
        private readonly BD_TCEntities _dbContext;
        private readonly ILogger _logger = Log.ForContext<UbicacionRepository>();

        public UbicacionRepository(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }

        public bool ExisteUbicacion(Ubicaciones_mdl ubicacion)
        {
            try
            {
                _logger.Information("Verificando existencia de ubicación - Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}",
                    ubicacion?.Instalacion ?? "N/A",
                    ubicacion?.Almacen ?? "N/A",
                    ubicacion?.Zona ?? "N/A");

                var existe = _dbContext.RFID_ZONA
                    .Any(x => x.INS_Clave == ubicacion.Instalacion &&
                             x.ALM_Clave == ubicacion.Almacen &&
                             x.ZON_Clave == ubicacion.Zona);

                _logger.Information("Resultado de verificación de ubicación: {Existe}", existe);
                return existe;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al verificar la existencia de la ubicación");
                throw new Exception("Error al verificar la existencia de la ubicación", ex);
            }
        }
    }
} 