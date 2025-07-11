using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;

namespace AppAPITecnipesaConnect.Application.ProcesoLecturas.Services.Interfaces
{
    /// <summary>
    /// Servicio especializado para búsqueda de procesos de lectura
    /// </summary>
    public interface IProcesoLecturaSearchService
    {
        /// <summary>
        /// Busca un proceso de lectura por criterios específicos (ID o ubicación)
        /// </summary>
        /// <param name="dto">DTO con los criterios de búsqueda</param>
        /// <returns>El proceso encontrado o null si no existe</returns>
        RFID_FOLIO_LECTURAS FindByCriteria(UpdateProcesoLecturaEstatusDto dto);
        
        /// <summary>
        /// Busca un proceso específico por ID
        /// </summary>
        /// <param name="idLectura">ID del proceso a buscar</param>
        /// <returns>El proceso encontrado o null si no existe</returns>
        RFID_FOLIO_LECTURAS FindById(string idLectura);
        
        /// <summary>
        /// Busca procesos por ubicación
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos en la ubicación</returns>
        List<RFID_FOLIO_LECTURAS> FindByLocation(Ubicaciones_mdl ubicacion);
        
        /// <summary>
        /// Obtiene todos los procesos activos en una ubicación específica
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos activos</returns>
        List<RFID_FOLIO_LECTURAS> GetActiveProcessesByLocation(Ubicaciones_mdl ubicacion);
        
        /// <summary>
        /// Busca procesos que no estén finalizados en una ubicación
        /// </summary>
        /// <param name="ubicacion">Ubicación donde buscar</param>
        /// <returns>Lista de procesos no finalizados</returns>
        List<RFID_FOLIO_LECTURAS> GetNonFinishedProcessesByLocation(Ubicaciones_mdl ubicacion);
    }
} 