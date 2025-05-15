using MediatR;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Interfaces;
using Serilog;
using System;
using System.Threading;
using System.Threading.Tasks;
using AppAPITecnipesaConnect.Domain.ProcesoLecturas.Mapper;

namespace AppAPITecnipesaConnect.Applicacion.ProcesoLecturas.Queries
{
    public class GetProcesoLecturaByIdQueryHandler : IRequestHandler<GetProcesoLecturaByIdQuery, ProcesoLecturaDto>
    {
        private readonly IProcesoLecturasRepository _procesoLecturasRepository;
        private readonly MapProcesoLectura _mapProcesoLectura;
        private readonly ILogger _logger;

        public GetProcesoLecturaByIdQueryHandler(
            IProcesoLecturasRepository procesoLecturasRepository,
            MapProcesoLectura mapProcesoLectura)
        {
            _procesoLecturasRepository = procesoLecturasRepository;
            _mapProcesoLectura = mapProcesoLectura;
            _logger = Log.ForContext<GetProcesoLecturaByIdQueryHandler>();
        }

        public async Task<ProcesoLecturaDto> Handle(GetProcesoLecturaByIdQuery request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Buscando proceso de lectura con ID: {IdLectura}", request.IdLectura);

                var procesoLectura = _procesoLecturasRepository.ReadByidLectura(request.IdLectura);

                if (procesoLectura == null)
                {
                    _logger.Warning("No se encontró el proceso de lectura con ID: {IdLectura}", request.IdLectura);
                    return null;
                }

                var procesoLecturaDto = _mapProcesoLectura.ProcesoLecturaToDto(procesoLectura);
                
                _logger.Information("Proceso de lectura encontrado exitosamente");
                return procesoLecturaDto;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al buscar el proceso de lectura con ID: {IdLectura}", request.IdLectura);
                throw new Exception($"Error al buscar el proceso de lectura: {ex.Message}", ex);
            }
        }
    }
} 