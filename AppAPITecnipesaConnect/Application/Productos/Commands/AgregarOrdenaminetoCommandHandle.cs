using AppAPITecnipesaConnect.Domain.Productos.Interfaces;
using AppAPITecnipesaConnect.Infrastructure.Repositories;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace AppAPITecnipesaConnect.Application.Productos.Commands
{
    public class AgregarOrdenaminetoCommandHandle : IRequestHandler<AgregarOrdenamientoCommand, bool>
    {
        private readonly ILogger _logger;
        private readonly IProductoRepository _productoRepository;

       
        public AgregarOrdenaminetoCommandHandle(IProductoRepository productoRepository)
        {
            _productoRepository = productoRepository;
            _logger = Log.ForContext<AgregarOrdenaminetoCommandHandle>();
        }

        /// <summary>
        /// Parsea de forma segura la fecha de caducidad usando el mismo formato que el validador
        /// </summary>
        /// <param name="fechaCaducidad">String con la fecha de caducidad en formato 'yyyy-MM-dd'</param>
        /// <returns>DateTime? con la fecha parseada o null si no es válida</returns>
        private DateTime? ParseFechaCaducidad(string fechaCaducidad)
        {
            if (string.IsNullOrEmpty(fechaCaducidad))
                return null;

            if (DateTime.TryParseExact(
                fechaCaducidad,
                "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime fecha))
            {
                return fecha;
            }

            _logger.Warning($"No se pudo parsear la fecha de caducidad: {fechaCaducidad}. Formato esperado: yyyy-MM-dd");
            return null;
        }

        // El handler confía en que el validador ya validó todos los datos correctamente
        public async Task<bool> Handle(AgregarOrdenamientoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Procesando el comando AgregarOrdenamiento...");

                // 1. Obtener el producto directamente por clave (optimizado)
                var producto = await _productoRepository.GetByClaveAsync(request.Ordenamiento.Clave);

                if (producto == null)
                {
                    _logger.Warning($"No existe producto con clave: {request.Ordenamiento.Clave}");
                    return false;
                }

                // 2. Obtener el tipo de ordenamiento del producto
                var tipoOrdenamiento = producto.TOR_Clave?.ToUpper();

                // 3. Crear el nuevo ordenamiento según el tipo
                if (tipoOrdenamiento == "NS")
                {
                    // Crear nuevo TID
                    var nuevoTID = new RFID_TID
                    {
                        TID_Clave = request.Ordenamiento.Identificador,
                        TID_Asignado = producto.ART_Clave,
                        TID_NumSerie = request.Ordenamiento.Numero_Serie,
                        TID_Dato1 = request.Ordenamiento.Dato1,
                        TID_Dato2 = request.Ordenamiento.Dato2,
                        TID_FechaRegistro = DateTime.Now,
                        TID_Estatus = "V",
                        USU_Clave = request.UsuClave
                    };

                    // Insertar solo el nuevo TID
                    await _productoRepository.AddOrdenamientoTID(new List<RFID_TID> { nuevoTID });
                }
                else
                {
                    // Crear nuevo EPC para todos los demás tipos (LO, FC, MX, NA)
                    var nuevoEPC = new RFID_ARTICULO_EPC
                    {
                        ART_Clave = producto.ART_Clave,
                        EPC_EPC = request.Ordenamiento.Identificador,
                        EPC_LOTE = request.Ordenamiento.Lote,
                        EPC_Fec_Caducidad = ParseFechaCaducidad(request.Ordenamiento.Caducidad),
                        EPC_Dato1 = request.Ordenamiento.Dato1,
                        EPC_Dato2 = request.Ordenamiento.Dato2,
                        EPC_FechaRegistro = DateTime.Now,
                        EPC_Estatus = "V",
                        USU_Clave = request.UsuClave
                    };

                    // Insertar solo el nuevo EPC
                    await _productoRepository.AddOrdenamientoEPC(new List<RFID_ARTICULO_EPC> { nuevoEPC });
                }

                _logger.Information("Ordenamiento agregado exitosamente");
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error al procesar el comando AgregarOrdenamiento");
                return false;
            }
        }
    }
}