using SistemaTiquetesAereos.Data;
using System;
using System.Linq;

namespace SistemaTiquetesAereos.Services
{
    public class GestionService
    {
        private readonly AppDbContext _context;

        public GestionService(AppDbContext context)
        {
            _context = context;
        }

        public void RegistrarAerolinea(string nombre)
        {
            var aerolinea = new Aerolinea { Nombre = nombre };
            _context.Aerolineas.Add(aerolinea);
            _context.SaveChanges();
            Console.WriteLine("✅ Aerolínea registrada con éxito.");
        }

        public void RegistrarVuelo(string numero, int origenId, int destinoId, DateTime salida, decimal precio)
        {
            var vuelo = new Vuelo 
            { 
                NumeroVuelo = numero, 
                OrigenId = origenId, 
                DestinoId = destinoId, 
                FechaSalida = salida, 
                Precio = precio 
            };
            _context.Vuelos.Add(vuelo);
            _context.SaveChanges();
            Console.WriteLine("✅ Vuelo registrado con éxito.");
        }
    }
}