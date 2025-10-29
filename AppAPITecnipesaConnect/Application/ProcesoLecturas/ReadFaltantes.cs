using AppAPITecnipesaConnect.Domain.Lecturas.Mapper;
using AppAPITecnipesaConnect.Domain.Lecturas.Models;
using AppAPITecnipesaConnect.Domain.Lecturas.Services;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Applicacion.Lecturas
{
    public class ReadFaltantes
    {
        private readonly IProcesoLecturasRepository _lecturaRepository;
        private readonly MapEsperado _mapper_Clone;
        private readonly ILogger _logger = Log.ForContext<ReadFaltantes>();
        private readonly CalcularFaltantes _calcularFaltantes;

        public ReadFaltantes(IProcesoLecturasRepository lecturaRepository, MapEsperado mapper_Clone, CalcularFaltantes calcularFaltantes)
        {
            _lecturaRepository = lecturaRepository;
            _mapper_Clone = mapper_Clone;
            _calcularFaltantes = calcularFaltantes;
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
                var faltantes = _calcularFaltantes.CalcularProductosFaltantes(
                    procesosLectura.RFID_ESPERADO.ToList(),
                    lecturasValidas);
                //CalcularFaltantes(FoSumarLecturasProductotHash(lecturasValidas), procesosLectura.RFID_ESPERADO.ToList());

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
    }
}