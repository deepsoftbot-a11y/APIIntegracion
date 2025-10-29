using AppAPITecnipesaConnect.Infrastructure.Services.BBDD;
using System.Collections.Generic;
using System.Linq;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Services
{
    public class CalcularFaltantes
    {
        public List<RFID_ESPERADO> CalcularProductosFaltantes(List<RFID_ESPERADO> esperados, List<RFID_LECTURAS_AG> lecturas)
        {
            var faltantes = new List<RFID_ESPERADO>();

            foreach (var item in esperados)
            {
                var lecturasFiltradas = lecturas.Where(l =>
                item.ESP_Producto.Equals(l.LAG_articuloclave) &&
                (string.IsNullOrEmpty(item.ESP_IDE) || item.ESP_IDE.Equals(l.LAG_epc)) &&
                (string.IsNullOrEmpty(item.ESP_NS) || item.ESP_NS.Equals(l.LAG_ns)) &&
                (string.IsNullOrEmpty(item.ESP_LO) || item.ESP_LO.Equals(l.LAG_lote)) &&
                (item.ESP_FC == null || item.ESP_FC?.ToString("dd-MM-yyyy") == l.LAG_fechacaducidad?.ToString("dd-MM-yyyy")) &&
                (string.IsNullOrEmpty(item.ESP_Dato1) || item.ESP_Dato1.Equals(l.LAG_Dato3)) &&
                (string.IsNullOrEmpty(item.ESP_Dato2) || item.ESP_Dato2.Equals(l.LAG_Dato4))
                ).ToList();

                if (!lecturasFiltradas.Any())
                {
                    faltantes.Add(item);
                    continue;
                }

                var cantidadLeida = lecturasFiltradas.Sum(l => l.LAG_cantidad);

                var diferencia = item.ESP_Cantidad - cantidadLeida;

                if (diferencia > 0)
                {
                    item.ESP_Cantidad = diferencia;
                    faltantes.Add(item);
                }
            }

            return faltantes;
        }
    }
}