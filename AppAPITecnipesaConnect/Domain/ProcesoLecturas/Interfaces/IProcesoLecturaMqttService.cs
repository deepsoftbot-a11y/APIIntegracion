using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Threading.Tasks;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces
{
    /// <summary>
    /// Servicio para comunicación MQTT con procesos de lectura
    /// </summary>
    public interface IProcesoLecturaMqttService
    {
        /// <summary>
        /// Notifica la activación de un proceso de lectura
        /// </summary>
        /// <param name="procesoDto">DTO del proceso a activar</param>
        /// <param name="instalacion">Instalación del proceso</param>
        /// <param name="almacen">Almacén del proceso</param>
        /// <param name="zona">Zona del proceso</param>
        /// <returns>True si la notificación fue exitosa</returns>
        Task<bool> NotificarActivacionProcesoAsync(ProcesoLecturaCreateDto procesoDto, string instalacion, string almacen, string zona);
        
        /// <summary>
        /// Notifica la desactivación de un proceso de lectura
        /// </summary>
        /// <param name="folio">Folio del proceso</param>
        /// <param name="instalacion">Instalación del proceso</param>
        /// <param name="almacen">Almacén del proceso</param>
        /// <param name="zona">Zona del proceso</param>
        /// <returns>True si la notificación fue exitosa</returns>
        Task<bool> NotificarDesactivacionProcesoAsync(string folio, string instalacion, string almacen, string zona);
        
        /// <summary>
        /// Notifica la actualización de un proceso de lectura
        /// </summary>
        /// <param name="proceso">Proceso de lectura actualizado</param>
        /// <returns>True si la notificación fue exitosa</returns>
        Task<bool> NotificarActualizacionProcesoAsync(RFID_FOLIO_LECTURAS proceso);
        
        /// <summary>
        /// Notifica el control de baliza para un proceso
        /// </summary>
        /// <param name="controlBaliza">DTO con los comandos de baliza</param>
        /// <param name="proceso">Proceso de lectura asociado</param>
        /// <returns>True si la notificación fue exitosa</returns>
        Task<bool> NotificarControlBalizaAsync(ControlBalizaDto controlBaliza, RFID_FOLIO_LECTURAS proceso);
    }
} 