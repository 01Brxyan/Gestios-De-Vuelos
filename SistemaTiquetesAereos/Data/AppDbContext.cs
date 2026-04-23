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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración para evitar errores de referencia circular en Vuelos
            modelBuilder.Entity<Vuelo>()
                .HasOne(v => v.Origen)
                .WithMany()
                .HasForeignKey(v => v.OrigenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Vuelo>()
                .HasOne(v => v.Destino)
                .WithMany()
                .HasForeignKey(v => v.DestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación 1:1 entre Tiquete y Reserva
            modelBuilder.Entity<Tiquete>()
                .HasOne(t => t.Reserva)
                .WithOne(r => r.Tiquete)
                .HasForeignKey<Tiquete>(t => t.ReservaId);
        }
    }
}