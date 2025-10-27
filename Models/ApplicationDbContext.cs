using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RegistroFacturas_MVC.Models
{
    public class ApplicationDbContext : DbContext
    {
        // Constructor:
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Tablas que se deben crear
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<FacturaItem> FacturaItems { get; set; }

    }
}
