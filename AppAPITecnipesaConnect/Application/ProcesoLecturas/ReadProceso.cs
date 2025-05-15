using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using System;
using System.Collections.Generic;
using Serilog;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;

namespace AppAPITecnipesaConnect.Applicacion.Lecturas
{
    public class ReadProceso
    {
        private readonly IProcesoLecturasRepository _lecturaRepository;
        private readonly MapProcesoLectura _mapProcesoLectura;
        private readonly ILogger _logger = Log.ForContext<ReadProceso>();
        
        public ReadProceso(IProcesoLecturasRepository lecturaRepository, MapProcesoLectura mapProcesoLectura)
        {
            _lecturaRepository = lecturaRepository;
            _mapProcesoLectura = mapProcesoLectura;
        }

        public List<ProcesosLecturas_mdl> AllProcesosByUbicacion(string Instalacion, string Almacen, string Zona)
        {
            try
            {
                _logger.Information("Buscando procesos de lectura para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);
                
                var ubicacion = new Ubicaciones_mdl { Instalacion = Instalacion, Almacen = Almacen, Zona = Zona};
                var procesosLectura = _lecturaRepository.ReadByUbicacion(ubicacion);

                if (procesosLectura == null || procesosLectura.Count == 0)
                {
                    _logger.Warning("No se encontraron procesos de lectura para la ubicación especificada");
                    return new List<ProcesosLecturas_mdl>();
                }

                _logger.Debug("Encontrados {Cantidad} procesos de lectura para la ubicación especificada", procesosLectura.Count);
                
                // Se mapean los procesos de lectura
                var procesosLecturaMapped = _mapProcesoLectura.CombinarLista(procesosLectura);
                
                _logger.Information("Mapeo completado. Total procesos mapeados: {Cantidad}", procesosLecturaMapped?.Count ?? 0);
                return procesosLecturaMapped;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener y mapear procesos de lectura para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);
                throw;
            }
        }

        public List<ProcesosLecturas_mdl> AllProcesosActivosByUbicacion(string Instalacion, string Almacen, string Zona)
        {
            try
            {
                _logger.Information("Buscando procesos de lectura activos para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);
                
                var ubicacion = new Ubicaciones_mdl { Instalacion = Instalacion, Almacen = Almacen, Zona = Zona};
                var procesosLectura = _lecturaRepository.ReadByUbicacionActivos(ubicacion);

                if (procesosLectura == null || procesosLectura.Count == 0)
                {
                    _logger.Warning("No se encontraron procesos de lectura activos para la ubicación especificada");
                    return new List<ProcesosLecturas_mdl>();
                }

                if (procesosLectura.Count > 1)
                {
                    var errorMsg = "Existe más de un proceso de lectura activo en la ubicación especificada";
                    _logger.Error(errorMsg);
                    throw new Exception(errorMsg);
                }

                _logger.Debug("Encontrado proceso de lectura activo para la ubicación especificada");
                
                // Se mapean los procesos de lectura
                var procesosLecturaMapped = _mapProcesoLectura.CombinarLista(procesosLectura);
                
                _logger.Information("Mapeo completado. Total procesos mapeados: {Cantidad}", procesosLecturaMapped?.Count ?? 0);
                return procesosLecturaMapped;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener y mapear procesos de lectura activos para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}", 
                    Instalacion, Almacen, Zona);
                throw;
            }
        }
    }
}