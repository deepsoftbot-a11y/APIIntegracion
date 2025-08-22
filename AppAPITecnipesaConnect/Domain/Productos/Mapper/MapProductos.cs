using System;
using System.Collections.Generic;
using System.Linq;
using AppAPITecnipesaConnect.Domain.Productos.DTOs;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;

namespace AppAPITecnipesaConnect.Domain.Productos.Mapper
{
    public class MapProductos
    {
        public List<ProductoDto> CombinarListaConObjeto<T>(List<T> lista, RFID_ARTICULO extra)
        {
            ExpressMapper.Mapper.Reset();
            ExpressMapper.Mapper.Register<T, ProductoDto>()
                .Member(dest => dest.ART_Clave, src => extra.ART_Clave)
                .Member(dest => dest.ART_Descripcion, src => extra.ART_Descripcion)
                .Member(dest => dest.ART_Dato1, src => extra.ART_Dato1)
                .Member(dest => dest.ART_Dato2, src => extra.ART_Dato2)
                .Member(dest => dest.TOR_Clave, src => extra.TOR_Clave);
            // Mapear lista
            return ExpressMapper.Mapper.Map<List<T>, List<ProductoDto>>(lista);
        }

        public RFID_ARTICULO MapToEntity(ProductoAddDto dto, string usuClave)
        {
            var producto = new RFID_ARTICULO
            {
                ART_Clave = dto.Clave,
                ART_Descripcion = dto.Descripcion,
                TOR_Clave = dto.Tipo_Ordenamiento,
                ART_Dato1 = dto.Dato1,
                ART_Dato2 = dto.Dato2,
                ART_FechaRegistro = DateTime.Now,
                ART_TipoIdentificacion = "EPC",
                ART_Estatus = "V",
                USU_Clave = usuClave ?? "Sistema" // Fallback si no se proporciona el usuario
            };

            if (dto.Ordenamientos != null && dto.Ordenamientos.Any())
            {
                if (dto.Tipo_Ordenamiento != "NS")
                {
                    producto.ART_TipoIdentificacion = "EPC";
                    producto.RFID_ARTICULO_EPC = dto.Ordenamientos.Select(o => new RFID_ARTICULO_EPC
                    {
                        ART_Clave = dto.Clave,
                        EPC_LOTE = o.Lote,
                        EPC_Fec_Caducidad = !string.IsNullOrEmpty(o.Caducidad) ? DateTime.Parse(o.Caducidad) : (DateTime?)null,
                        EPC_EPC = o.Identificador,
                        EPC_Dato1 = o.Dato1,
                        EPC_Dato2 = o.Dato2,
                        EPC_FechaRegistro = DateTime.Now,
                        EPC_Estatus = "V",
                        USU_Clave = usuClave ?? "Sistema"
                    }).ToList();
                }
                else
                {
                    producto.ART_TipoIdentificacion = "TID";
                    producto.RFID_TID = dto.Ordenamientos.Select(o => new RFID_TID
                    {
                        TID_Asignado = dto.Clave,
                        TID_NumSerie = o.Numero_Serie,
                        TID_Clave = o.Identificador,
                        TID_Dato1 = o.Dato1,
                        TID_Dato2 = o.Dato2,
                        TID_FechaRegistro = DateTime.Now,
                        //Agregamos EL campo de estatus cuando se crea un proceso con numero de serie
                        TID_Estatus = "V",
                        USU_Clave = usuClave ?? "Sistema"
                    }).ToList();
                }
            }

            return producto;
        }

        public List<RFID_ARTICULO> MapToEntityList(List<ProductoAddDto> dtos, string usuClave)
        {
            if (dtos == null || !dtos.Any())
                return new List<RFID_ARTICULO>();

            return dtos.Select(dto => MapToEntity(dto, usuClave)).ToList();
        }

        public RFID_ARTICULO MapToEntity(ProductoUpdateDto dto, string usuClave)
        {
            var producto = new RFID_ARTICULO
            {
                ART_Clave = dto.Clave,
                ART_Descripcion = dto.Descripcion,
                ART_Dato1 = dto.Dato1,
                ART_Dato2 = dto.Dato2,
                USU_Clave = usuClave ?? "Sistema" // Fallback si no se proporciona el usuario
            };

            if (dto.Ordenamientos != null && dto.Ordenamientos.Any())
            {
                // Para actualización, asumimos que el tipo de ordenamiento ya está establecido
                // y solo actualizamos los datos básicos
                producto.RFID_ARTICULO_EPC = dto.Ordenamientos.Select(o => new RFID_ARTICULO_EPC
                {
                    ART_Clave = dto.Clave,
                    EPC_LOTE = o.Lote,
                    EPC_Fec_Caducidad = !string.IsNullOrEmpty(o.Caducidad) ? DateTime.Parse(o.Caducidad) : (DateTime?)null,
                    EPC_EPC = o.Identificador,
                    EPC_Dato1 = o.Dato1,
                    EPC_Dato2 = o.Dato2,
                    USU_Clave = usuClave ?? "Sistema"
                }).ToList();
            }

            return producto;
        }

        /// <summary>
        /// Mapea los datos de actualización a una entidad existente
        /// </summary>
        /// <param name="productoExistente">Entidad existente a actualizar</param>
        /// <param name="dto">Datos de actualización</param>
        public void MapToExistingEntity(RFID_ARTICULO productoExistente, ProductoUpdateDto dto)
        {
            // Actualizar solo los campos permitidos
            productoExistente.ART_Descripcion = dto.Descripcion;
            productoExistente.ART_Dato1 = dto.Dato1;
            productoExistente.ART_Dato2 = dto.Dato2;

            // Actualizar ordenamientos si se proporcionan
            if (dto.Ordenamientos != null && dto.Ordenamientos.Any())
            {
                // Determinar el tipo de ordenamiento basado en el producto existente
                if (productoExistente.TOR_Clave == "NS")
                {
                    // Para tipo "NS" usar RFID_TID
                    if (productoExistente.RFID_TID != null)
                    {
                        // Actualizar solo los TID que coincidan con los identificadores proporcionados
                        foreach (var ordenamiento in dto.Ordenamientos)
                        {
                            var tidExistente = productoExistente.RFID_TID
                                .FirstOrDefault(t => t.TID_Clave == ordenamiento.Identificador);

                            // El identificador ya fue validado en el controlador, por lo que debe existir
                            if (tidExistente != null)
                            {
                                // Actualizar el TID existente
                                tidExistente.TID_NumSerie = ordenamiento.Numero_Serie;
                                tidExistente.TID_Dato1 = ordenamiento.Dato1;
                                tidExistente.TID_Dato2 = ordenamiento.Dato2;
                            }
                        }
                    }
                }
                else
                {
                    // Para todos los demás tipos usar RFID_ARTICULO_EPC
                    if (productoExistente.RFID_ARTICULO_EPC != null)
                    {
                        // Actualizar solo los EPC que coincidan con los identificadores proporcionados
                        foreach (var ordenamiento in dto.Ordenamientos)
                        {
                            var epcExistente = productoExistente.RFID_ARTICULO_EPC
                                .FirstOrDefault(e => e.EPC_EPC == ordenamiento.Identificador);

                            // El identificador ya fue validado en el controlador, por lo que debe existir
                            if (epcExistente != null)
                            {
                                // Actualizar solo los campos modificables del EPC existente
                                epcExistente.EPC_LOTE = ordenamiento.Lote;
                                epcExistente.EPC_Fec_Caducidad = !string.IsNullOrEmpty(ordenamiento.Caducidad) ? DateTime.Parse(ordenamiento.Caducidad) : (DateTime?)null;
                                epcExistente.EPC_Dato1 = ordenamiento.Dato1;
                                epcExistente.EPC_Dato2 = ordenamiento.Dato2;
                                // No se actualiza ART_Clave porque ya está establecida y es inmutable
                            }
                        }
                    }
                }
            }
        }
    }
}