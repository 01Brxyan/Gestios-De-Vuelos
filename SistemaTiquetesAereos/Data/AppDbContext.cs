using Microsoft.EntityFrameworkCore;

namespace SistemaTiquetesAereos.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Aerolinea> Aerolineas { get; set; } = null!;
        public DbSet<Aeropuerto> Aeropuertos { get; set; } = null!;
        public DbSet<Vuelo> Vuelos { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Tiquete> Tiquetes { get; set; } = null!;
        public DbSet<Equipaje> Equipajes { get; set; } = null!;
        public DbSet<PoliticaEquipaje> PoliticasEquipaje { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string conn = "server=localhost;database=tiquetes_db;user=root;password=1234";
            optionsBuilder.UseMySql(conn, ServerVersion.AutoDetect(conn));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Evita errores de ciclo en las ciudades de origen y destino
            modelBuilder.Entity<Vuelo>().HasOne(v => v.Origen).WithMany().HasForeignKey(v => v.OrigenId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Vuelo>().HasOne(v => v.Destino).WithMany().HasForeignKey(v => v.DestinoId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}