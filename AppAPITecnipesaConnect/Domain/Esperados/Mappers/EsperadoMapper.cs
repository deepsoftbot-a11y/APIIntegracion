using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Domain.Esperados.Mappers
{
    public static class EsperadoMapper
    {
        private static DateTime? ParseFechaCaducidad(string fecha)
        {
            if (string.IsNullOrEmpty(fecha))
                return null;

            if (DateTime.TryParse(fecha, out DateTime resultado))
                return resultado;

            return null;
        }

        public static RFID_ESPERADO ToEntity(EsperadoCreateDto dto)
        {
            return new RFID_ESPERADO
            {
                FOL_Folio = dto.IDLectura,
                ESP_Producto = dto.Clave,
                ESP_Cantidad = dto.Cantidad,
                ESP_NS = dto.Numero_Serie,
                ESP_LO = dto.Lote,
                ESP_FC = ParseFechaCaducidad(dto.Caducidad),
                ESP_IDE = dto.Identificador,
                ESP_Dato1 = dto.Dato1,
                ESP_Dato2 = dto.Dato2
            };
        }

        public static List<RFID_ESPERADO> ToEntityList(List<EsperadoCreateDto> dtos)
        {
            return dtos.Select(dto => ToEntity(dto)).ToList();
        }

        public static EsperadoCreateDto ToDto(RFID_ESPERADO entity)
        {
            return new EsperadoCreateDto
            {
                IDLectura = entity.FOL_Folio,
                Clave = entity.ESP_Producto,
                Cantidad = entity.ESP_Cantidad,
                Numero_Serie = entity.ESP_NS,
                Lote = entity.ESP_LO,
                Caducidad = entity.ESP_FC?.ToString("yyyy-MM-dd"),
                Identificador = entity.ESP_IDE,
                Dato1 = entity.ESP_Dato1,
                Dato2 = entity.ESP_Dato2
            };
        }

        public static List<EsperadoCreateDto> ToDtoList(List<RFID_ESPERADO> entities)
        {
            return entities.Select(entity => ToDto(entity)).ToList();
        }

        public static void UpdateEntity(RFID_ESPERADO entity, EsperadoCreateDto dto)
        {
            entity.FOL_Folio = dto.IDLectura;
            entity.ESP_Producto = dto.Clave;
            entity.ESP_Cantidad = dto.Cantidad;
            entity.ESP_NS = dto.Numero_Serie;
            entity.ESP_LO = dto.Lote;
            entity.ESP_FC = ParseFechaCaducidad(dto.Caducidad);
            entity.ESP_IDE = dto.Identificador;
            entity.ESP_Dato1 = dto.Dato1;
            entity.ESP_Dato2 = dto.Dato2;
        }
    }
} 