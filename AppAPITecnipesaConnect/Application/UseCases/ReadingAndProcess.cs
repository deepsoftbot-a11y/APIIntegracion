using AppAPITecnipesaConnect.Domain.IRepository;
using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Linq;
using Serilog;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;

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
        private readonly ILogger _logger = Log.ForContext<ReadingAndProcess>();

        public ReadingAndProcess(IProcesoLecturasRepository lecturaRepository, MapProcesoLectura mapProcesoLectura, MapLecturas mapLecturas,
            ITRepository<RFID_LECTURAS> tRepository, ITRepository<RFID_LECTURAS_AG> cRepository, MapEsperado mapEsperado)
        {
            _procesolecturaRepository = lecturaRepository;
            _mapProcesoLectura = mapProcesoLectura;
            _mapLecturas = mapLecturas;
            _lecturasTRepository = tRepository;
            _lecturasCRepository = cRepository;
            _mapEsperado = mapEsperado;
        }

        public bool Execute(Lecturas_mdl lecturas_Mdl)
        {
            try
            {
                _logger.Information("Iniciando ejecución de proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso?.FOL_Folio);

                // obtener el proceso de lectura
                var procesoLectura = _procesolecturaRepository.ReadByidLectura(lecturas_Mdl.Proceso.FOL_Folio);
                
                // si no existe el proceso de lectura, se crea uno nuevo
                if (procesoLectura == null)
                {
                    _logger.Information("Creando nuevo proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);

                    procesoLectura = _mapProcesoLectura.ProcesoLectura(lecturas_Mdl.Proceso);

                    // Procesar esperados
                    if (lecturas_Mdl.Esperados != null && lecturas_Mdl.Esperados.Any())
                    {
                        _logger.Debug("Procesando {Cantidad} esperados", lecturas_Mdl.Esperados.Count);
                        var esperados = _mapEsperado.Esperados(lecturas_Mdl.Esperados);
                        procesoLectura.RFID_ESPERADO = esperados;
                    }

                    if (!_procesolecturaRepository.CreateProcesoLectura(procesoLectura))
                    {
                        _logger.Error("Error al crear el proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                        return false;
                    }
                }

                // Procesar lecturas de tags
                if (lecturas_Mdl.LecturasTag != null && lecturas_Mdl.LecturasTag.Any())
                {
                    _logger.Debug("Procesando {Cantidad} lecturas de tags", lecturas_Mdl.LecturasTag.Count);
                    var lecturasTag = _mapLecturas.Tag(lecturas_Mdl.LecturasTag);
                    if (!_lecturasTRepository.CreateList(lecturasTag))
                    {
                        _logger.Error("Error al crear las lecturas de tags para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                        return false;
                    }
                }

                // Procesar lecturas de catálogo
                if (lecturas_Mdl.LecturasCatalogo != null && lecturas_Mdl.LecturasCatalogo.Any())
                {
                    _logger.Debug("Procesando {Cantidad} lecturas de catálogo", lecturas_Mdl.LecturasCatalogo.Count);
                    var lecturasCatalogo = _mapLecturas.Catalogo(lecturas_Mdl.LecturasCatalogo);
                    if (!_lecturasCRepository.CreateList(lecturasCatalogo))
                    {
                        _logger.Error("Error al crear las lecturas de catálogo para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                        return false;
                    }
                }

                _logger.Information("Proceso de lectura completado exitosamente para Folio: {Folio}", lecturas_Mdl.Proceso.FOL_Folio);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error en la ejecución del proceso de lectura para Folio: {Folio}", lecturas_Mdl.Proceso?.FOL_Folio);
                throw;
            }
        }
    }
}