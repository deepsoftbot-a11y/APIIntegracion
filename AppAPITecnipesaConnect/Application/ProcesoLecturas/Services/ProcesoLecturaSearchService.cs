using AppAPITecnipesaConnect.Application.ProcesoLecturas.Services.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using Serilog;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Application.ProcesoLecturas.Services
{
    /// <summary>
    /// Implementación del servicio de búsqueda de procesos de lectura
    /// </summary>
    public class ProcesoLecturaSearchService : IProcesoLecturaSearchService
    {
        private readonly IProcesoLecturasRepository _repository;
        private readonly ILogger _logger;

        // Constantes para estados del proceso
        private static class ProcesoEstatus
        {
            public const int Activo = 1;
            public const int Pausado = 2;
            public const int Finalizado = 3;
        }

        /// <summary>
        /// Constructor del servicio
        /// </summary>
        /// <param name="repository">Repositorio de procesos de lectura</param>
        /// <param name="logger">Logger para registrar operaciones</param>
        public ProcesoLecturaSearchService(IProcesoLecturasRepository repository, ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <summary>
        /// Busca un proceso de lectura por criterios específicos (ID o ubicación)
        /// </summary>
        /// <param name="dto">DTO con los criterios de búsqueda</param>
        /// <returns>El proceso encontrado o null si no existe</returns>
        public RFID_FOLIO_LECTURAS FindByCriteria(UpdateProcesoLecturaEstatusDto dto)
        {
            _logger.Debug("Buscando proceso de lectura con ID: {ID_Lectura}", dto.ID_Lectura);

            // Primero intentar buscar por ID específico
            var procesoLectura = FindById(dto.ID_Lectura);
            
            if (procesoLectura != null)
            {
                _logger.Debug("Proceso encontrado por ID: {@ProcesoLectura}", procesoLectura);
                return procesoLectura;
            }

            // Si no se encuentra por ID, buscar por ubicación
            return FindByLocationAndUpdateDto(dto);
        }

        /// <summary>
        /// Busca un proceso específico por ID
        /// </summary>
        /// <param name="idLectura">ID del proceso a buscar</param>
        /// <returns>El proceso encontrado o null si no existe</returns>
        public RFID_FOLIO_LECTURAS FindById(string idLectura)
        {
            if (string.IsNullOrWhiteSpace(idLectura))
            {
                _logger.Debug("ID de lectura es null o vacío");
                return null;
            }

            var proceso = _repository.ReadByidLectura(idLectura);
            
            if (proceso != null)
            {
                _logger.Debug("Proceso encontrado por ID: {ID_Lectura}", idLectura);
            }
            else
            {
                _logger.Debug("No se encontró proceso con ID: {ID_Lectura}", idLectura);
            }

            return proceso;
        }

        /// <summary>
        /// Busca procesos por ubicación
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos en la ubicación</returns>
        public List<RFID_FOLIO_LECTURAS> FindByLocation(Ubicaciones_mdl ubicacion)
        {
            _logger.Debug("Buscando procesos por ubicación: {@Ubicacion}", ubicacion);
            
            var procesos = _repository.ReadByUbicacion(ubicacion);
            
            _logger.Debug("Procesos encontrados en ubicación: {Cantidad}", procesos?.Count ?? 0);
            
            return procesos ?? new List<RFID_FOLIO_LECTURAS>();
        }

        /// <summary>
        /// Obtiene todos los procesos activos en una ubicación específica
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos activos</returns>
        public List<RFID_FOLIO_LECTURAS> GetActiveProcessesByLocation(Ubicaciones_mdl ubicacion)
        {
            _logger.Debug("Buscando procesos activos por ubicación: {@Ubicacion}", ubicacion);
            
            var procesosActivos = _repository.ReadByUbicacionActivos(ubicacion);
            
            _logger.Debug("Procesos activos encontrados: {Cantidad}", procesosActivos?.Count ?? 0);
            
            return procesosActivos ?? new List<RFID_FOLIO_LECTURAS>();
        }

        /// <summary>
        /// Busca procesos que no estén finalizados en una ubicación
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos no finalizados</returns>
        public List<RFID_FOLIO_LECTURAS> GetNonFinishedProcessesByLocation(Ubicaciones_mdl ubicacion)
        {
            var todosLosProcesos = FindByLocation(ubicacion);
            var procesosNoFinalizados = todosLosProcesos.Where(p => p.FOL_Estatus != ProcesoEstatus.Finalizado).ToList();
            
            _logger.Debug("Procesos no finalizados encontrados: {Cantidad}", procesosNoFinalizados.Count);
            
            return procesosNoFinalizados;
        }

        /// <summary>
        /// Busca un proceso por ubicación y actualiza el DTO con el ID encontrado
        /// </summary>
        /// <param name="dto">DTO con la información de ubicación</param>
        /// <returns>El proceso encontrado o null si no existe</returns>
        private RFID_FOLIO_LECTURAS FindByLocationAndUpdateDto(UpdateProcesoLecturaEstatusDto dto)
        {
            var ubicacion = new Ubicaciones_mdl
            {
                Instalacion = dto.Instalacion,
                Almacen = dto.Almacen,
                Zona = dto.Zona
            };

            _logger.Debug("Buscando proceso por ubicación: {@Ubicacion}", ubicacion);

            var procesos = FindByLocation(ubicacion);
            var cantidadProcesos = procesos.Count;

            _logger.Debug("Procesos encontrados en ubicación: {Cantidad}", cantidadProcesos);

            switch (cantidadProcesos)
            {
                case 0:
                    _logger.Warning("No se encontró ningún proceso de lectura en la ubicación especificada");
                    return null;

                case 1:
                    var proceso = procesos.First();
                    if (proceso.FOL_Estatus == ProcesoEstatus.Finalizado)
                    {
                        _logger.Warning("El proceso encontrado ya está finalizado: {ID_Lectura}", proceso.FOL_Folio);
                        return null;
                    }
                    
                    // Actualizar el ID en el DTO para usar el proceso encontrado
                    dto.ID_Lectura = proceso.FOL_Folio;
                    _logger.Debug("Proceso encontrado por ubicación: {@Proceso}", proceso);
                    return proceso;

                default:
                    // Hay múltiples procesos, verificar si alguno no está finalizado
                    var procesosNoFinalizados = GetNonFinishedProcessesByLocation(ubicacion);
                    
                    if (procesosNoFinalizados.Count == 1)
                    {
                        var procesoActivo = procesosNoFinalizados.First();
                        dto.ID_Lectura = procesoActivo.FOL_Folio;
                        _logger.Debug("Proceso activo encontrado por ubicación: {@Proceso}", procesoActivo);
                        return procesoActivo;
                    }
                    
                    _logger.Warning("Existen múltiples procesos de lectura en la ubicación. Procesos no finalizados: {Cantidad}", procesosNoFinalizados.Count);
                    return null;
            }
        }
    }
} 