using Microsoft.EntityFrameworkCore;

namespace SistemaTiquetesAereos.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Aerolinea> Aerolineas { get; set; }
        public DbSet<Aeropuerto> Aeropuertos { get; set; }
        public DbSet<Vuelo> Vuelos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Tiquete> Tiquetes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "server=localhost;database=tiquetes_db;user=root;password=1234", 
                    ServerVersion.AutoDetect("server=localhost;database=tiquetes_db;user=root;password=1234")
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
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
        }
    }
}