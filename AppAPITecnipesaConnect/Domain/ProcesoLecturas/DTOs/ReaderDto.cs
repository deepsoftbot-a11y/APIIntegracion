using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AppAPITecnipesaConnect.Domain.ProcesoLecturas.DTOs
{
    public class ReaderDto
    {
        public string macaddress { get; set; }
        public string ip { get; set; }
        public int port { get; set; }
    }
}