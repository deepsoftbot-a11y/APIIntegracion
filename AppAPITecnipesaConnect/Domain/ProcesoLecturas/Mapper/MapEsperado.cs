using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Serilog;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Mapper
{
    public class MapEsperado
    {
        private readonly ILogger _logger = Log.ForContext<MapEsperado>();
        
        public RFID_ESPERADO ClonarEsperados(RFID_ESPERADO obj)
        {
            try
            {
                _logger.Debug("Clonando esperado con ID: {Id}", obj?.ESP_IDE ?? "N/A");
                
                var esperado = new RFID_ESPERADO
                {
                    ESP_Cantidad = obj.ESP_Cantidad,
                    ESP_Producto = obj.ESP_Producto,
                    FOL_Folio = obj.FOL_Folio,
                    ESP_FC = obj.ESP_FC,
                    ESP_LO = obj.ESP_LO,
                    ESP_NS = obj.ESP_NS,
                    ESP_IDE = obj.ESP_IDE,
                    ESP_Dato1 = obj.ESP_Dato1,
                    ESP_Dato2 = obj.ESP_Dato2
                };

                _logger.Debug("Esperado clonado exitosamente");
                return esperado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al clonar el objeto RFID_ESPERADO");
                throw new InvalidOperationException("Ocurrió un error al clonar el objeto RFID_ESPERADO.", ex);
            }
        }
        
        public List<Esperados_mdl> Esperados(List<RFID_ESPERADO> obj)
        {
            try
            {
                _logger.Information("Iniciando mapeo de {Cantidad} esperados a modelo", obj?.Count ?? 0);
                
                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<RFID_ESPERADO, Esperados_mdl>().
                Member(dest => dest.ESP_FC, src => src.ESP_FC.HasValue ? src.ESP_FC.Value.ToString("yyyy-MM-dd") : null);
                
                var resultado = ExpressMapper.Mapper.Map<List<RFID_ESPERADO>, List<Esperados_mdl>>(obj);
                
                _logger.Information("Mapeo de esperados a modelo completado. Total mapeados: {Cantidad}", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear esperados a modelo");
                throw new InvalidOperationException("Ocurrió un error al mapear los esperados a modelo.", ex);
            }
        }
        
        public List<RFID_ESPERADO> Esperados(List<Esperados_mdl> obj)
        {
            try
            {
                _logger.Information("Iniciando mapeo de {Cantidad} esperados a entidad", obj?.Count ?? 0);
                
                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<Esperados_mdl, RFID_ESPERADO>()
                .Member(dest => dest.ESP_FC, src => string.IsNullOrEmpty(src.ESP_FC)
                                ? (DateTime?)null
                                : DateTime.Parse(src.ESP_FC));
                
                var resultado = ExpressMapper.Mapper.Map<List<Esperados_mdl>, List<RFID_ESPERADO>>(obj);
                
                _logger.Information("Mapeo de esperados a entidad completado. Total mapeados: {Cantidad}", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear esperados a entidad");
                throw new InvalidOperationException("Ocurrió un error al mapear los esperados a entidad.", ex);
            }
        }
    }
}