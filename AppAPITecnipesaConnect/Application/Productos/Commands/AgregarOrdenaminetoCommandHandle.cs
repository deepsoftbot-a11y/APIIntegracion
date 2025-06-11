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
        // solo gestiona donde se procesa la infomacion, no si cumple con las reglas de negocio
        public async Task<bool> Handle(AgregarOrdenamientoCommand request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.Information("Procesando el comando AgregarOrdenamiento...");

                // 1. Validar que existe la clave del producto en la base de datos
                var productos = await _productoRepository.GetAllAsync();
                var producto = productos.FirstOrDefault(p => p.ART_Clave == request.Ordenamiento.Clave);

                if (producto == null)
                {
                    _logger.Warning($"No existe producto con clave: {request.Ordenamiento.Clave}");
                    return false;
                }

                // 2. Traer el producto de la base de datos (ya realizado arriba)

                // 3. Validar que el identificador no exista en la base de datos (Ambas tablas)
                // Suponiendo que RFID_ARTICULO_EPC y RFID_TID están accesibles desde producto
                bool existeEnEPC = await _productoRepository.ExisteIdentificadorEnEPC(request.Ordenamiento.Identificador);
                bool existeEnTID = await _productoRepository.ExisteIdentificadorEnTID(request.Ordenamiento.Identificador);

                if (existeEnEPC || existeEnTID)
                {
                    _logger.Warning($"El identificador {request.Ordenamiento.Identificador} ya existe en la base de datos.");
                    return false;
                }

                // 4. Del producto traer el tipo de ordenamiento (NA, LO, NS, FC y MX.)
                var tipoOrdenamiento = producto.TOR_Clave?.ToUpper();

                // 5-9. Insertar según el tipo de ordenamiento
                switch (tipoOrdenamiento)
                {
                    case "NS":
                        // Insertar en RFID_TID
                        if (producto.RFID_TID == null)
                            producto.RFID_TID = new List<RFID_TID>();
                        producto.RFID_TID.Add(new RFID_TID
                        {
                            TID_Clave = request.Ordenamiento.Identificador,
                            TID_Asignado = producto.ART_Clave,
                            TID_NumSerie = request.Ordenamiento.Numero_Serie,
                            TID_Dato1 = request.Ordenamiento.Dato1,
                            TID_Dato2 = request.Ordenamiento.Dato2,
                            TID_FechaRegistro = DateTime.Now,
                            TID_Estatus = "V",
                            USU_Clave = "Administrador"
                        });
                        break;

                    case "LO":
                        // Insertar en RFID_ARTICULO_EPC solo el lote
                        if (producto.RFID_ARTICULO_EPC == null)
                            producto.RFID_ARTICULO_EPC = new List<RFID_ARTICULO_EPC>();
                        producto.RFID_ARTICULO_EPC.Add(new RFID_ARTICULO_EPC
                        {
                            ART_Clave = producto.ART_Clave,
                            EPC_EPC = request.Ordenamiento.Identificador,
                            EPC_LOTE = request.Ordenamiento.Lote,
                            EPC_Fec_Caducidad = null,
                            EPC_Dato1 = request.Ordenamiento.Dato1,
                            EPC_Dato2 = request.Ordenamiento.Dato2,                            
                            EPC_FechaRegistro = DateTime.Now,
                            EPC_Estatus = "V",
                            USU_Clave = "Administrador" 
                        });
                        break;

                    case "FC":
                        // Insertar en RFID_ARTICULO_EPC solo la fecha de caducidad
                        if (producto.RFID_ARTICULO_EPC == null)
                            producto.RFID_ARTICULO_EPC = new List<RFID_ARTICULO_EPC>();
                        producto.RFID_ARTICULO_EPC.Add(new RFID_ARTICULO_EPC
                        {
                            ART_Clave = producto.ART_Clave,
                            EPC_EPC = request.Ordenamiento.Identificador,
                            EPC_LOTE = null,
                            EPC_Fec_Caducidad = string.IsNullOrEmpty(request.Ordenamiento.Caducidad)
                                ? (DateTime?)null
                                : DateTime.Parse(request.Ordenamiento.Caducidad),
                            EPC_Dato1 = request.Ordenamiento.Dato1,
                            EPC_Dato2 = request.Ordenamiento.Dato2,
                            EPC_FechaRegistro = DateTime.Now,
                            EPC_Estatus = "V",
                            USU_Clave = "Administrador"
                        });
                        break;

                    case "MX":
                        // Insertar en RFID_ARTICULO_EPC lote y fecha de caducidad
                        if (producto.RFID_ARTICULO_EPC == null)
                            producto.RFID_ARTICULO_EPC = new List<RFID_ARTICULO_EPC>();
                        producto.RFID_ARTICULO_EPC.Add(new RFID_ARTICULO_EPC
                        {
                            ART_Clave = producto.ART_Clave,
                            EPC_EPC = request.Ordenamiento.Identificador,
                            EPC_LOTE = request.Ordenamiento.Lote,
                            EPC_Fec_Caducidad = string.IsNullOrEmpty(request.Ordenamiento.Caducidad)
                                ? (DateTime?)null
                                : DateTime.Parse(request.Ordenamiento.Caducidad),
                            EPC_Dato1 = request.Ordenamiento.Dato1,
                            EPC_Dato2 = request.Ordenamiento.Dato2,
                            EPC_FechaRegistro = DateTime.Now,
                            EPC_Estatus = "V",
                            USU_Clave = "Administrador"
                        });
                        break;

                    case "NA":
                        // Insertar en RFID_ARTICULO_EPC sin datos adicionales
                        if (producto.RFID_ARTICULO_EPC == null)
                            producto.RFID_ARTICULO_EPC = new List<RFID_ARTICULO_EPC>();
                        producto.RFID_ARTICULO_EPC.Add(new RFID_ARTICULO_EPC
                        {
                            ART_Clave = producto.ART_Clave,
                            EPC_EPC = request.Ordenamiento.Identificador,
                            EPC_LOTE = null,
                            EPC_Fec_Caducidad = null,
                            EPC_Dato1 = request.Ordenamiento.Dato1,
                            EPC_Dato2 = request.Ordenamiento.Dato2,
                            EPC_FechaRegistro = DateTime.Now,
                            EPC_Estatus = "V",
                            USU_Clave = "Administrador"
                        });
                        break;

                    default:
                        _logger.Warning($"Tipo de ordenamiento desconocido: {tipoOrdenamiento}");
                        return false;
                }

                if (producto.RFID_ARTICULO_EPC != null)
                    await _productoRepository.AddOrdenamientoEPC(producto.RFID_ARTICULO_EPC);
                if (producto.RFID_TID != null)
                    await _productoRepository.AddOrdenamientoTID(producto.RFID_TID);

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