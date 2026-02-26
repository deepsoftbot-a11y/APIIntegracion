using AppAPITecnipesaConnect.Application.Lecturas;
using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System;
using System.Linq;

namespace AppAPITecnipesaConnect.Applicacion.UseCase
{
    public class ReadingAndProcess
    {
        private readonly IProcesoLecturasRepository _procesolecturaRepository;
        private readonly ITRepository<RFID_LECTURAS> _lecturasTRepository;
        private readonly ITRepository<RFID_LECTURAS_AG> _lecturasCRepository;
        private readonly MapProcesoLectura _mapProcesoLectura;
        private readonly MapLecturas _mapLecturas;
        private readonly MapEsperado _mapEsperado;
        private readonly BD_TCEntities _dbContext;
        private readonly LecturasPersistadasNotifier _notifier;
        private readonly ILogger _logger = Log.ForContext<ReadingAndProcess>();

        public ReadingAndProcess(IProcesoLecturasRepository lecturaRepository, MapProcesoLectura mapProcesoLectura, MapLecturas mapLecturas,
            ITRepository<RFID_LECTURAS> tRepository, ITRepository<RFID_LECTURAS_AG> cRepository, MapEsperado mapEsperado,
            BD_TCEntities dbContext, LecturasPersistadasNotifier notifier)
        {
            _procesolecturaRepository = lecturaRepository;
            _mapProcesoLectura = mapProcesoLectura;
            _mapLecturas = mapLecturas;
            _lecturasTRepository = tRepository;
            _lecturasCRepository = cRepository;
            _mapEsperado = mapEsperado;
            _dbContext = dbContext;
            _notifier = notifier;
        }

        public bool Execute(Lecturas_mdl lecturas_Mdl)
        {
            try
            {
                // --- FASE 1: MAPEO COMPLETO ---
                // Todo el mapeo ocurre antes de tocar la BD.
                // Si cualquier mapper lanza excepción, ningún registro ha sido persistido.
                var procesoExistente = _procesolecturaRepository.ReadByidLectura(lecturas_Mdl.Proceso.FOL_Folio);

                RFID_FOLIO_LECTURAS procesoMapeado = null;
                if (procesoExistente == null)
                {
                    _logger.Information("Mapeando nuevo proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                    procesoMapeado = _mapProcesoLectura.ProcesoLectura(lecturas_Mdl.Proceso);

                    if (lecturas_Mdl.Esperados != null && lecturas_Mdl.Esperados.Any())
                        procesoMapeado.RFID_ESPERADO = _mapEsperado.Esperados(lecturas_Mdl.Esperados);
                }

                var lecturasTag = (lecturas_Mdl.LecturasTag != null && lecturas_Mdl.LecturasTag.Any())
                    ? _mapLecturas.Tag(lecturas_Mdl.LecturasTag)
                    : null;

                var lecturasCatalogo = (lecturas_Mdl.LecturasCatalogo != null && lecturas_Mdl.LecturasCatalogo.Any())
                    ? _mapLecturas.Catalogo(lecturas_Mdl.LecturasCatalogo)
                    : null;

                // --- FASE 2: PERSISTENCIA ATÓMICA EN TRANSACCIÓN ---
                // Si cualquier insert falla, todos los cambios de esta llamada se revierten.
                using (var transaction = _dbContext.Database.BeginTransaction())
                {
                    try
                    {
                        if (procesoMapeado != null)
                        {
                            _logger.Information("Creando proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                            _procesolecturaRepository.CreateProcesoLectura(procesoMapeado);
                        }

                        if (lecturasTag != null)
                            _lecturasTRepository.CreateList(lecturasTag);

                        if (lecturasCatalogo != null)
                            _lecturasCRepository.CreateList(lecturasCatalogo);

                        transaction.Commit();

                        // --- FASE 3: NOTIFICACIÓN POST-PERSISTENCIA ---
                        // Fire-and-forget: calcula faltantes y los reporta por HTTP.
                        // Un fallo aquí no afecta el resultado de la operación principal.
                        _notifier.Notify(
                            folio: lecturas_Mdl.Proceso.FOL_Folio,
                            instalacion: lecturas_Mdl.Proceso.INS_Clave,
                            almacen: lecturas_Mdl.Proceso.ALM_Clave,
                            zona: lecturas_Mdl.Proceso.ZON_Clave,
                            lecturasCatalogo,
                            lecturasTag);

                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        _logger.Error(ex, "Error durante la persistencia para Folio: {Folio}. Transacción revertida.", lecturas_Mdl.Proceso?.FOL_Folio);
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error en la ejecución del proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso?.FOL_Folio);
                return false;
            }
        }
    }
}