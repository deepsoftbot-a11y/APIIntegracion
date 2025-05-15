using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.Lecturas.Models
{
    public class Evaluar_mdl
    {
        public string Producto { get; set; }
        public string Lote { get; set; }
        public string NS { get; set; }
        public string CAD { get; set; }
        public string IDE { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is Evaluar_mdl other)
            {
                return Producto == other.Producto &&
                       Lote == other.Lote &&
                       NS == other.NS &&
                       CAD == other.CAD &&
                       IDE == other.IDE;
            }
            return false;
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + (Producto != null ? Producto.GetHashCode() : 0);
                hash = hash * 23 + (Lote != null ? Lote.GetHashCode() : 0);
                hash = hash * 23 + (NS != null ? NS.GetHashCode() : 0);
                hash = hash * 23 + (CAD != null ? CAD.GetHashCode() : 0);
                hash = hash * 23 + (IDE != null ? IDE.GetHashCode() : 0);
                return hash;
            }
        }
    }
}