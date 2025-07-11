using AppAPITecnipesaConnect.Domain.Esperados.DTOs;
using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Domain.Esperados.Mappers
{
    public static class EsperadoMapper
    {
        private static string NormalizeString(string value)
        {
            if (string.IsNullOrEmpty(value) || string.IsNullOrWhiteSpace(value))
                return null;
            
            return value.Trim();
        }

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
                FOL_Folio = NormalizeString(dto.ID_Lectura),
                ESP_Producto = NormalizeString(dto.Producto),
                ESP_Cantidad = dto.Cantidad,
                ESP_NS = NormalizeString(dto.NS),
                ESP_LO = NormalizeString(dto.Lote),
                ESP_FC = ParseFechaCaducidad(dto.CAD),
                ESP_IDE = NormalizeString(dto.Identificador),
                ESP_Dato1 = NormalizeString(dto.Dato1),
                ESP_Dato2 = NormalizeString(dto.Dato2)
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
                ID_Lectura = entity.FOL_Folio,
                Producto = entity.ESP_Producto,
                Cantidad = entity.ESP_Cantidad,
                NS = entity.ESP_NS,
                Lote = entity.ESP_LO,
                CAD = entity.ESP_FC?.ToString("yyyy-MM-dd"),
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
            entity.FOL_Folio = NormalizeString(dto.ID_Lectura);
            entity.ESP_Producto = NormalizeString(dto.Producto);
            entity.ESP_Cantidad = dto.Cantidad;
            entity.ESP_NS = NormalizeString(dto.NS);
            entity.ESP_LO = NormalizeString(dto.Lote);
            entity.ESP_FC = ParseFechaCaducidad(dto.CAD);
            entity.ESP_IDE = NormalizeString(dto.Identificador);
            entity.ESP_Dato1 = NormalizeString(dto.Dato1);
            entity.ESP_Dato2 = NormalizeString(dto.Dato2);
        }
    }
} 