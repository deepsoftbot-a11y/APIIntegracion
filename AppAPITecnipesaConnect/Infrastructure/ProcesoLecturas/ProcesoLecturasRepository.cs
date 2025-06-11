using AppAPITecnipesaConnect.Domain.Ubicaciones.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;

namespace AppAPITecnipesaConnect.Infrastructure.Lecturas
{
    public class ProcesoLecturasRepository : IProcesoLecturasRepository
    {
        private readonly BD_TCEntities _dbContext;
        private readonly ILogger _logger = Log.ForContext<ProcesoLecturasRepository>();

        public ProcesoLecturasRepository(BD_TCEntities dbContext)
        {
            _dbContext = dbContext;
        }

        public bool CreateEsperados(List<RFID_ESPERADO> esperados)
        {
            try
            {
                _logger.Information("Iniciando creación de {Cantidad} esperados en la base de datos", esperados?.Count ?? 0);

                _dbContext.RFID_ESPERADO.AddRange(esperados);
                _dbContext.SaveChanges();

                _logger.Information("Esperados creados exitosamente en la base de datos");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear la lista de esperados en la base de datos");
                throw new Exception("Error al crear la lista de esperados", ex);
            }
        }

        public bool CreateProcesoLectura(RFID_FOLIO_LECTURAS lectura)
        {
            try
            {
                _logger.Information("Iniciando creación de proceso de lectura con Folio: {Folio}", lectura?.FOL_Folio ?? "N/A");

                _dbContext.RFID_FOLIO_LECTURAS.Add(lectura);
                _dbContext.SaveChanges();

                _logger.Information("Proceso de lectura creado exitosamente en la base de datos");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al crear el proceso de lectura en la base de datos");
                throw new Exception("Error al crear el proceso de lectura", ex);
            }
        }

        public RFID_FOLIO_LECTURAS ReadByidLectura(string idLectura)
        {
            try
            {
                _logger.Information("Buscando proceso de lectura por ID: {IdLectura}", idLectura);

                var resultado = _dbContext.RFID_FOLIO_LECTURAS
                    .FirstOrDefault(x => x.FOL_Folio == idLectura);

                if (resultado == null)
                {
                    _logger.Warning("No se encontró proceso de lectura con ID: {IdLectura}", idLectura);
                }
                else
                {
                    _logger.Information("Proceso de lectura encontrado con ID: {IdLectura}", idLectura);
                }

                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener la lectura por ID: {IdLectura}", idLectura);
                throw new Exception("Error al obtener la lectura por ID", ex);
            }
        }

        public List<RFID_FOLIO_LECTURAS> ReadByUbicacion(Ubicaciones_mdl ubicacion)
        {
            try
            {
                _logger.Information("Buscando procesos de lectura para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}",
                    ubicacion?.Instalacion ?? "N/A", ubicacion?.Almacen ?? "N/A", ubicacion?.Zona ?? "N/A");

                var resultado = _dbContext.RFID_FOLIO_LECTURAS
                    .Where(x => x.INS_Clave == ubicacion.Instalacion && x.ALM_Clave == ubicacion.Almacen && x.ZON_Clave == ubicacion.Zona)
                    .ToList();

                _logger.Information("Se encontraron {Cantidad} procesos de lectura para la ubicación especificada", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener las lecturas por ubicación");
                throw new Exception("Error al obtener las lecturas por ubicación", ex);
            }
        }

        public List<RFID_FOLIO_LECTURAS> ReadByUbicacionActivos(Ubicaciones_mdl ubicacion)
        {
            try
            {
                _logger.Information("Buscando procesos de lectura activos para Instalación: {Instalacion}, Almacén: {Almacen}, Zona: {Zona}",
                    ubicacion?.Instalacion ?? "N/A", ubicacion?.Almacen ?? "N/A", ubicacion?.Zona ?? "N/A");

                var resultado = _dbContext.RFID_FOLIO_LECTURAS
                    .Where(x => x.INS_Clave == ubicacion.Instalacion &&
                               x.ALM_Clave == ubicacion.Almacen &&
                               x.ZON_Clave == ubicacion.Zona &&
                               x.FOL_Estatus == 1)
                    .ToList();

                _logger.Information("Se encontraron {Cantidad} procesos de lectura activos para la ubicación especificada", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener las lecturas activas por ubicación");
                throw new Exception("Error al obtener las lecturas activas por ubicación", ex);
            }
        }

        public List<RFID_LECTURAS_AG> ReadLecturasByDireccion(string idLectura, string direccion)
        {
            try
            {
                _logger.Information("Buscando lecturas por dirección para ID: {IdLectura}, Dirección: {Direccion}", idLectura, direccion);

                var resultado = _dbContext.RFID_LECTURAS_AG
                        .Where(x => x.LAG_Folio == idLectura)
                        .GroupBy(x => x.LAG_identificador)
                        .Select(g => g.OrderByDescending(x => x.LAG_fechar).FirstOrDefault())
                        .Where(x => x != null && x.LAG_es == direccion)
                        .ToList();

                _logger.Information("Se encontraron {Cantidad} lecturas para la dirección especificada", resultado?.Count ?? 0);
                return resultado;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al obtener las lecturas por dirección");
                throw new Exception("Error al obtener las lecturas por dirección", ex);
            }
        }

        public bool Update(RFID_FOLIO_LECTURAS lectura)
        {
            try
            {
                _logger.Information("Iniciando actualización de proceso de lectura con Folio: {Folio}", lectura?.FOL_Folio ?? "N/A");

                var procesoLectura = _dbContext.RFID_FOLIO_LECTURAS.FirstOrDefault(x => x.FOL_Folio == lectura.FOL_Folio);

                if (procesoLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con Folio: {Folio}", lectura?.FOL_Folio ?? "N/A");
                    return false;
                }

                procesoLectura.FOL_Estatus = lectura.FOL_Estatus;
                _dbContext.SaveChanges();

                _logger.Information("Proceso de lectura actualizado exitosamente en la base de datos");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al actualizar el proceso de lectura en la base de datos");
                throw new Exception("Error al actualizar el proceso de lectura", ex);
            }
        }

        public ProcesoLecturaPorIdUbicacionDto GetByIdOrUbicacion(string ID_Lectura, string Instalacion, string Almacen, string Zona, out ResultDto resultDto)
        {
            resultDto = null;

            bool tieneUbicacion = !string.IsNullOrEmpty(Instalacion) && !string.IsNullOrEmpty(Almacen) && !string.IsNullOrEmpty(Zona);

            if (string.IsNullOrEmpty(ID_Lectura) && !tieneUbicacion)
            {
                resultDto = new ResultDto
                {
                    Success = false,
                    Message = "No se proporcionó ID_Lectura, Instalacion, Almacen y Zona",
                    Errors = new List<string>(),
                    Warnings = new List<string>()
                };
                return null;
            }

            // 1. Buscar por ID_Lectura si se proporciona
            if (!string.IsNullOrEmpty(ID_Lectura))
            {
                var result = ReadByidLectura(ID_Lectura);

                if (result == null) 
                {
                    // Si no encuentra por ID, intenta por ubicación si está completa               
                    resultDto = new ResultDto
                    {
                        Success = false,
                        Message = $"No se encontró el proceso de lectura con ID: {ID_Lectura}.",
                        Errors = new List<string>(),
                        Warnings = new List<string>()
                    };
                    return null;
                }

                if (result.FOL_Estatus == 3) 
                {
                    resultDto = new ResultDto
                    {
                        Success = false,
                        Message = "No se encontró el proceso de lectura o ya se encuentra finalizado."
                    };
                    return null;
                }

                if (result != null)
                    return MapToDto(result);

                return null;
            }

            // 2. Buscar por ubicación
            if (tieneUbicacion)
            {
                var procesosLectura = _dbContext.RFID_FOLIO_LECTURAS
                    .Where(x => x.INS_Clave == Instalacion && x.ALM_Clave == Almacen && x.ZON_Clave == Zona && x.FOL_Estatus != 3)
                    .ToList();

                switch (procesosLectura.Count)
                {
                    case 0:
                        resultDto = new ResultDto
                        {
                            Success = false,
                            Message = "No se encontró ningún proceso de lectura en la ubicación.",
                            Errors = new List<string>(),
                            Warnings = new List<string>()
                        };
                        return null;
                    case 1:
                        return MapToDto(procesosLectura[0]);
                    default:
                        resultDto = new ResultDto
                        {
                            Success = false,
                            Message = "Se encontraron múltiples procesos de lectura.",
                            Warnings = procesosLectura.Select(x => x.FOL_Folio).ToList()
                        };
                        return null;
                }
            }

            // Si llega aquí, no encontró nada
            resultDto = new ResultDto
            {
                Success = false,
                Message = "No se encontró ningún proceso de lectura.",
                Errors = new List<string>(),
                Warnings = new List<string>()
            };
            return null;
        }

        // Método privado para mapear a DTO
        private ProcesoLecturaPorIdUbicacionDto MapToDto(RFID_FOLIO_LECTURAS entity)
        {
            return new ProcesoLecturaPorIdUbicacionDto
            {
                ID_Lectura = entity.FOL_Folio,
                CampoLibre = entity.FOL_CampoLibre,
                Estatus = entity.FOL_Estatus == 1 ? "Iniciado" :
                          entity.FOL_Estatus == 2 ? "Pausado" :
                          entity.FOL_Estatus == 3 ? "Finalizado" : "Desconocido",
                TipoProceso = entity.FOL_TipoProceso == 0 ? "Inventario" :
                              entity.FOL_TipoProceso == 1 ? "Salida" :
                              entity.FOL_TipoProceso == 2 ? "Entrada" : "Desconocido",
                FechaInicio = entity.FOL_FechaInicio.ToString("yyyy-MM-dd HH:mm:ss"),
                FechaModificacion = entity.FOL_FechaFin?.ToString("yyyy-MM-dd HH:mm:ss"),
                Instalacion = entity.INS_Clave,
                Almacen = entity.ALM_Clave,
                Zona = entity.ZON_Clave
            };
        }
    }
}