using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Infrastructure.Lecturas
{
    public class LecturasCatalogoRepository : ITRepository<RFID_LECTURAS_AG>
    {
        private readonly BD_TCEntities _dbContext;
        private readonly ILogger _logger = Log.ForContext<LecturasCatalogoRepository>();
        
        public LecturasCatalogoRepository(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }
        public bool Create(RFID_LECTURAS_AG entity)
        {
            _logger.Warning("Método Create no implementado en LecturasCatalogoRepository");
            throw new NotImplementedException();
        }

        public bool CreateList(List<RFID_LECTURAS_AG> entity)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} lecturas de catálogo en la base de datos", entity?.Count ?? 0);
                
                _dbContext.RFID_LECTURAS_AG.AddRange(entity);
                _dbContext.SaveChanges();
                
                _logger.Information("Lecturas de catálogo creadas exitosamente en la base de datos");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear la lista de lecturas de catálogo en la base de datos");
                throw new Exception("Error al crear la lista de lecturas", ex);
            }
        }

        public void Delete(string id)
        {
            _logger.Warning("Método Delete no implementado en LecturasCatalogoRepository");
            throw new NotImplementedException();
        }

        public List<RFID_LECTURAS_AG> GetAll()
        {
            _logger.Warning("Método GetAll no implementado en LecturasCatalogoRepository");
            throw new NotImplementedException();
        }

        public RFID_LECTURAS_AG GetById(string id)
        {
            _logger.Warning("Método GetById no implementado en LecturasCatalogoRepository");
            throw new NotImplementedException();
        }

        public void Update(RFID_LECTURAS_AG entity)
        {
            _logger.Warning("Método Update no implementado en LecturasCatalogoRepository");
            throw new NotImplementedException();
        }
    }
}