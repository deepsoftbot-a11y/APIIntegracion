using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using Serilog;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper
{
    public class MapProcesoLectura
    {
        private readonly ILogger _logger = Log.ForContext<MapProcesoLectura>();
        
        public List<ProcesosLecturas_mdl> CombinarLista(List<RFID_FOLIO_LECTURAS> lista)
        {
            try
            {
                _logger.Information("Iniciando mapeo de {Cantidad} procesos de lectura a modelo", lista?.Count ?? 0);
                
                // Mapear lista
                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<RFID_FOLIO_LECTURAS, ProcesosLecturas_mdl>();
                
                var resultado = ExpressMapper.Mapper.Map<List<RFID_FOLIO_LECTURAS>, List<ProcesosLecturas_mdl>>(lista);
                
                _logger.Information("Mapeo de procesos de lectura a modelo completado. Total mapeados: {Cantidad}", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear procesos de lectura a modelo");
                throw new InvalidOperationException("Ocurrió un error al mapear los procesos de lectura a modelo.", ex);
            }
        }
        
        public RFID_FOLIO_LECTURAS ProcesoLectura(ProcesosLecturas_mdl lectura)
        {
            try
            {
                _logger.Information("Iniciando mapeo de proceso de lectura a entidad con Folio: {Folio}", lectura?.FOL_Folio ?? "N/A");
                
                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<ProcesosLecturas_mdl, RFID_FOLIO_LECTURAS>();
                
                // Mapear lista
                var resultado = ExpressMapper.Mapper.Map<ProcesosLecturas_mdl, RFID_FOLIO_LECTURAS>(lectura);
                
                _logger.Information("Mapeo de proceso de lectura a entidad completado");
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear proceso de lectura a entidad");
                throw new InvalidOperationException("Ocurrió un error al mapear el proceso de lectura a entidad.", ex);
            }
        }

        public RFID_FOLIO_LECTURAS ProcesoLecturaDTO(ProcesoLecturaCreateDto lectura)
        {
            try
            {
                _logger.Information("Iniciando mapeo de proceso de lectura a entidad con Folio: {Folio}", lectura?.ID_Lectura ?? "N/A");

                ExpressMapper.Mapper.Reset();
                ExpressMapper.Mapper.Register<ProcesoLecturaCreateDto, RFID_FOLIO_LECTURAS>()
                    .Member(dest => dest.FOL_Folio, src => src.ID_Lectura)
                    .Member(dest => dest.INS_Clave, src => src.Instalacion)
                    .Member(dest => dest.ALM_Clave, src => src.Almacen)
                    .Member(dest => dest.ZON_Clave, src => src.Zona)
                    .Member(dest => dest.FOL_TipoProceso, src => src.Tipo_Proceso)
                    .Member(dest => dest.FOL_CampoLibre, src => src.Campo_Libre)
                    .Member(dest => dest.FOL_Sentido, src => src.Sentido)
                    .Member(dest => dest.FOL_ControlBaliza, src => src.Control_Baliza)
                    .Member(dest => dest.FOL_Validador, src => src.Validador)
                    .Member(dest => dest.FOL_Match, src => src.Catalogo)
                    .Member(dest => dest.FOL_Estatus, src => src.Estatus) // Asignar valor por defecto
                    .Member(dest => dest.FOL_FechaFin, src => DateTime.Now)
                    .Member(dest => dest.FOL_FechaInicio, src => DateTime.Now)
                    .Member(dest => dest.USU_Clave_Inicio, src => "Administrador")
                    .Member(dest => dest.USU_Clave_Fin, src => "Administrador");    


                // Mapear lista
                var resultado = ExpressMapper.Mapper.Map<ProcesoLecturaCreateDto, RFID_FOLIO_LECTURAS>(lectura);

                _logger.Information("Mapeo de proceso de lectura a entidad completado");
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al mapear proceso de lectura a entidad");
                throw new InvalidOperationException("Ocurrió un error al mapear el proceso de lectura a entidad.", ex);
            }
        }

        public ProcesoLecturaDto ProcesoLecturaToDto(RFID_FOLIO_LECTURAS procesoLectura)
        {
            ExpressMapper.Mapper.Reset();
            ExpressMapper.Mapper.Register<RFID_FOLIO_LECTURAS, ProcesoLecturaDto>()
                .Member(dest => dest.ID_Lectura, src => src.FOL_Folio)
                .Member(dest => dest.Instalacion, src => src.INS_Clave)
                .Member(dest => dest.Almacen, src => src.ALM_Clave)
                .Member(dest => dest.Zona, src => src.ZON_Clave)
                .Member(dest => dest.Campo_Libre, src => src.FOL_CampoLibre)
                .Member(dest => dest.Estatus, src => src.FOL_Estatus)
                .Member(dest => dest.Tipo_Proceso, src => src.FOL_TipoProceso)
                .Member(dest => dest.Sentido, src => src.FOL_Sentido)
                .Member(dest => dest.Catalogo, src => src.FOL_Match)
                .Member(dest => dest.Validador, src => src.FOL_Validador)
                .Member(dest => dest.Control_Baliza, src => src.FOL_ControlBaliza);

            return ExpressMapper.Mapper.Map<RFID_FOLIO_LECTURAS, ProcesoLecturaDto>(procesoLectura);
        }
    }
}