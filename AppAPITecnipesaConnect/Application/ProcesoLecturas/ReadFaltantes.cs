using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;
using Serilog;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;

namespace AppAPITecnipesaConnect.Applicacion.Lecturas
{
    public class ReadFaltantes
    {
        private readonly IProcesoLecturasRepository _lecturaRepository;
        private readonly MapEsperado _mapper_Clone;
        private readonly ILogger _logger = Log.ForContext<ReadFaltantes>();

        public ReadFaltantes(IProcesoLecturasRepository lecturaRepository, MapEsperado mapper_Clone)
        {
            _lecturaRepository = lecturaRepository;
            _mapper_Clone = mapper_Clone;
        }

        public List<Esperados_mdl> AllFaltantes(string idLectura)
        {
            try
            {
                _logger.Information("Iniciando cálculo de faltantes para lectura ID: {IdLectura}", idLectura);

                var procesosLectura = _lecturaRepository.ReadByidLectura(idLectura);

                if (procesosLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura para ID: {IdLectura}", idLectura);
                    throw new Exception("No se encontraron el proceso de lectura.");
                }

                _logger.Debug("Obteniendo lecturas válidas para ID: {IdLectura}", idLectura);
                var lecturasValidas = _lecturaRepository.ReadLecturasByDireccion(idLectura, procesosLectura.FOL_TipoProceso.ToString());

                _logger.Debug("Calculando faltantes para {CantidadLecturas} lecturas válidas", lecturasValidas?.Count ?? 0);
                var faltantes = CalcularFaltantes(FoSumarLecturasProductotHash(lecturasValidas), procesosLectura.RFID_ESPERADO.ToList());

                _logger.Information("Se encontraron {CantidadFaltantes} faltantes para la lectura {IdLectura}", 
                    faltantes?.Count ?? 0, idLectura);

                return _mapper_Clone.Esperados(faltantes);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al calcular faltantes para lectura ID: {IdLectura}", idLectura);
                throw;
            }
        }

        private Dictionary<Evaluar_mdl, RFID_LECTURAS_AG> FoSumarLecturasProductotHash(List<RFID_LECTURAS_AG> LoLecturas)
        {
            try
            {
                _logger.Debug("Iniciando suma de lecturas por producto. Total lecturas: {CantidadLecturas}", LoLecturas?.Count ?? 0);

                var result = new Dictionary<Evaluar_mdl, RFID_LECTURAS_AG>();
                int total = 0;

                foreach (var lectura in LoLecturas)
                {
                    total += lectura.LAG_cantidad;

                    var key = new Evaluar_mdl
                    {
                        Producto = lectura.LAG_articuloclave,
                        Lote = string.IsNullOrEmpty(lectura.LAG_lote) ? null : lectura.LAG_lote,
                        NS = string.IsNullOrEmpty(lectura.LAG_ns) ? null : lectura.LAG_ns,
                        CAD = lectura.LAG_fechacaducidad?.ToString("dd-MM-yyyy"),
                        IDE = string.IsNullOrEmpty(lectura.LAG_ns) ? (string.IsNullOrEmpty(lectura.LAG_epc) ? null : lectura.LAG_epc) : lectura.LAG_ns
                    };

                    if (result.TryGetValue(key, out var existingLectura))
                    {
                        existingLectura.LAG_cantidad += lectura.LAG_cantidad;
                        _logger.Debug("Actualizando cantidad para producto {Producto}. Nueva cantidad: {Cantidad}", 
                            key.Producto, existingLectura.LAG_cantidad);
                    }
                    else
                    {
                        result[key] = new RFID_LECTURAS_AG
                        {
                            LAG_articuloclave = lectura.LAG_articuloclave,
                            LAG_descripcion = lectura.LAG_descripcion,
                            LAG_cantidad = lectura.LAG_cantidad,
                            LAG_Folio = lectura.LAG_Folio,
                            LAG_ns = lectura.LAG_ns,
                            LAG_lote = lectura.LAG_lote,
                            LAG_fechacaducidad = lectura.LAG_fechacaducidad,
                            LAG_es = lectura.LAG_es,
                            LAG_epc = lectura.LAG_epc,
                            LAG_Dato1 = lectura.LAG_Dato1,
                            LAG_Dato2 = lectura.LAG_Dato2,
                            LAG_Dato3 = lectura.LAG_Dato3,
                            LAG_Dato4 = lectura.LAG_Dato4,
                            LAG_fechar = lectura.LAG_fechar
                        };
                        _logger.Debug("Agregando nuevo producto {Producto} con cantidad {Cantidad}", 
                            key.Producto, lectura.LAG_cantidad);
                    }
                }

                _logger.Information("Suma de lecturas completada. Total productos: {TotalProductos}, Cantidad total: {CantidadTotal}", 
                    result.Count, total);

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al sumar las lecturas por producto");
                throw new Exception("Error al sumar las lecturas por producto: " + ex.Message);
            }
        }

        private List<RFID_ESPERADO> CalcularFaltantes(Dictionary<Evaluar_mdl, RFID_LECTURAS_AG> lecturas, List<RFID_ESPERADO> esperados)
        {
            try
            {
                _logger.Debug("Iniciando cálculo de faltantes. Esperados: {CantidadEsperados}", esperados?.Count ?? 0);

                var faltantes = new List<RFID_ESPERADO>();

                //Validar si no hay lecturas
                if (lecturas.Count == 0)
                {
                    _logger.Warning("No hay lecturas para calcular faltantes");
                    return esperados;
                }

                foreach (var item in esperados)
                {
                    var key = new Evaluar_mdl
                    {
                        Producto = item.ESP_Producto,
                        Lote = string.IsNullOrEmpty(item.ESP_LO) ? null : item.ESP_LO,
                        NS = string.IsNullOrEmpty(item.ESP_NS) ? null : item.ESP_NS,
                        CAD = item.ESP_FC?.ToString("dd-MM-yyyy"),
                        IDE = string.IsNullOrEmpty(item.ESP_NS) ? (string.IsNullOrEmpty(item.ESP_IDE) ? null : item.ESP_IDE) : item.ESP_NS
                    };

                    if (lecturas.TryGetValue(key, out var lectura))
                    {
                        var metricas = FiCalcularMetricas(item.ESP_Cantidad, lectura.LAG_cantidad);

                        if (metricas[1] > 0)
                        {
                            var esperadoClone = _mapper_Clone.ClonarEsperados(item);
                            esperadoClone.ESP_Cantidad = metricas[1];

                            lock (faltantes)
                            {
                                faltantes.Add(esperadoClone);
                            }
                            _logger.Debug("Faltante encontrado para producto {Producto}. Cantidad faltante: {CantidadFaltante}", 
                                item.ESP_Producto, metricas[1]);
                        }

                        lectura.LAG_cantidad = metricas[3];
                    }
                    else
                    {
                        var esperadoClone = _mapper_Clone.ClonarEsperados(item);

                        lock (faltantes)
                        {
                            faltantes.Add(esperadoClone);
                        }

                        _logger.Debug("Faltante encontrado para producto {Producto}. Cantidad faltante: {CantidadFaltante}",
                                item.ESP_Producto, item.ESP_Cantidad);
                    }
                }

                _logger.Information("Cálculo de faltantes completado. Total faltantes: {CantidadFaltantes}", faltantes.Count);
                return faltantes;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al calcular faltantes");
                throw;
            }
        }

        private int[] FiCalcularMetricas(int LiCantidaEsperados, int LiCantidadLeidos)
        {
            //Operacuiones para calcular las metricas
            int LiDiferencia = LiCantidaEsperados - LiCantidadLeidos;
            if (LiDiferencia >= 0)
            {
                return new int[] { LiCantidaEsperados, LiDiferencia, LiCantidadLeidos, 0 };
            }
            else
            {
                return new int[] { LiCantidaEsperados, 0, LiCantidaEsperados, -LiDiferencia };
            }
        }
    }
}