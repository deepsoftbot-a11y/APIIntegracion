using System.Data.Entity;

namespace AppAPITecnipesaConnect.Infrastructure.Services.BBDD
{
    public class BD_TCEntities : DbContext
    {
        public BD_TCEntities() : base("name=BD_TCEntities")
        {
        }

        public DbSet<RFID_ARTICULO> RFID_ARTICULO { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }

    public class RFID_ARTICULO
    {
        public int ART_ID { get; set; }
        public string ART_CODIGO { get; set; }
        public string ART_NOMBRE { get; set; }
        public string ART_DESCRIPCION { get; set; }
        public decimal? ART_PRECIO { get; set; }
        public int? ART_STOCK { get; set; }
        public System.DateTime? ART_FECHA_CREACION { get; set; }
        public System.DateTime? ART_FECHA_MODIFICACION { get; set; }
    }
} 