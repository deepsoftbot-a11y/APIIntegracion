using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Mapper
{
    public class MapLecturas
    {
        private readonly ILogger _logger = Log.ForContext<MapLecturas>();
        
        public List<RFID_LECTURAS_AG> Catalogo(List<LecturasCatalogo_mdl> lecturasCatalogo)
        {
            try
            {
                _logger.Information("Iniciando mapeo de {Cantidad} lecturas de catálogo", lecturasCatalogo?.Count ?? 0);
                
                var lecturas = new List<RFID_LECTURAS_AG>();

                foreach (var item in lecturasCatalogo)
                {
                    var lectura = new RFID_LECTURAS_AG
                    {
                        LAG_fechacaducidad = string.IsNullOrEmpty(item.LAG_fechacaducidad)
                            ? (DateTime?)null
                            : DateTime.Parse(item.LAG_fechacaducidad),
                        LAG_fechar = DateTime.Parse(item.LAG_fechar),
                        LAG_almacen = item.LAG_almacen,
                        LAG_cantidad = item.LAG_cantidad,
                        LAG_instalacion = item.LAG_instalacion,
                        LAG_zona = item.LAG_zona,
                        LAG_articuloclave = item.LAG_articuloclave,
                        LAG_lote = item.LAG_lote,
                        LAG_ns = item.LAG_ns,
                        LAG_Dato1 = item.LAG_Dato1,
                        LAG_Dato2 = item.LAG_Dato2,
                        LAG_Dato3 = item.LAG_Dato3,
                        LAG_Dato4 = item.LAG_Dato4,
                        LAG_es = item.LAG_es,
                        LAG_identificador = item.LAG_identificador,
                        LAG_epc = item.LAG_epc,
                        LAG_descripcion = item.LAG_descripcion,
                        LAG_combinado = item.LAG_combinado,
                        LAG_Folio = item.LAG_Folio,
                        LAG_MacAddress = item.LAG_MacAddress,
                        LAG_usuario = item.LAG_usuario
                    };
                    lecturas.Add(lectura);
                }
                
                _logger.Information("Mapeo de lecturas de catálogo completado. Total mapeadas: {Cantidad}", lecturas.Count);
                return lecturas;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear lecturas del catálogo");
                throw new InvalidOperationException("Ocurrió un error al mapear las lecturas del catálogo.", ex);
            }
        }

        public List<RFID_LECTURAS> Tag(List<LecturasTag_mdl> lecturas)
        {
            try
            {
                _logger.Information("Iniciando mapeo de {Cantidad} lecturas de tags", lecturas?.Count ?? 0);
                
                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<LecturasTag_mdl, RFID_LECTURAS>()
                    .Member(x => x.LEC_Folio, y => y.idlectura)
                    .Member(x => x.LEC_Tid, y => y.tid)
                    .Member(x => x.LEC_Epc, y => y.epc)
                    .Member(x => x.LEC_Cantidad, y => y.count)
                    .Member(x => x.LEC_FechaRegistro, y => DateTime.Parse(y.timestamp))
                    .Member(x => x.LEC_FechaFin, y => DateTime.Parse(y.timestamp))
                    .Member(x => x.LEC_Mac, y => y.macaddress)
                    .Member(x => x.LEC_Puerto, y => y.port);
                
                var resultado = ExpressMapper.Mapper.Map<List<LecturasTag_mdl>, List<RFID_LECTURAS>>(lecturas);
                
                _logger.Information("Mapeo de lecturas de tags completado. Total mapeadas: {Cantidad}", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear lecturas de tags");
                throw new InvalidOperationException("Ocurrió un error al mapear las lecturas de tags.", ex);
            }
        }
    }
}