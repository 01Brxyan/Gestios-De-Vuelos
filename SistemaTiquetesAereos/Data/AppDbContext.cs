using Microsoft.EntityFrameworkCore;

namespace SistemaTiquetesAereos.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Aerolinea> Aerolineas { get; set; }
        public DbSet<Aeropuerto> Aeropuertos { get; set; }
        public DbSet<Vuelo> Vuelos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Tiquete> Tiquetes { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Usamos la configuración que te funcionó (IP 127.0.0.1 y clave 1234)
                var connectionString = "server=127.0.0.1;port=3306;database=tiquetes_db;user=root;password=1234;AllowPublicKeyRetrieval=True;SSL Mode=None;";
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

       
        }
    }
}