using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Infrastructure.Lecturas
{
    public class LecturasTagRepository : ITRepository<RFID_LECTURAS>
    {
        private readonly BD_TCEntities _dbContext;
        private readonly ILogger _logger = Log.ForContext<LecturasTagRepository>();
        
        public LecturasTagRepository(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }
        public bool Create(RFID_LECTURAS entity)
        {
            _logger.Warning("Método Create no implementado en LecturasTagRepository");
            throw new NotImplementedException();
        }

        public bool CreateList(List<RFID_LECTURAS> entity)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} lecturas de tags en la base de datos", entity?.Count ?? 0);
                
                _dbContext.RFID_LECTURAS.AddRange(entity);
                _dbContext.SaveChanges();
                
                _logger.Information("Lecturas de tags creadas exitosamente en la base de datos");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear la lista de lecturas de tags en la base de datos");
                throw new Exception("Error al crear la lista de lecturas: " + ex.Message, ex);
            }
        }

        public void Delete(string id)
        {
            _logger.Warning("Método Delete no implementado en LecturasTagRepository");
            throw new NotImplementedException();
        }

        public List<RFID_LECTURAS> GetAll()
        {
            _logger.Warning("Método GetAll no implementado en LecturasTagRepository");
            throw new NotImplementedException();
        }

        public RFID_LECTURAS GetById(string id)
        {
            _logger.Warning("Método GetById no implementado en LecturasTagRepository");
            throw new NotImplementedException();
        }

        public void Update(RFID_LECTURAS entity)
        {
            _logger.Warning("Método Update no implementado en LecturasTagRepository");
            throw new NotImplementedException();
        }
    }
}