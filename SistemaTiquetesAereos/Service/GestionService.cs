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
            Console.WriteLine("Aerolínea registrada con éxito.");
        }

        // Método para mostrar los aeropuertos que insertaste en MySQL
        public void ListarAeropuertos()
        {
            var aeropuertos = _context.Aeropuertos.ToList();
            Console.WriteLine("\n--- Aeropuertos Disponibles ---");
            foreach (var a in aeropuertos)
            {
                Console.WriteLine($"ID: {a.Id} | {a.Nombre} ({a.Ciudad}, {a.Pais})");
            }
        }

        public void RegistrarVuelo(string numero, int origenId, int destinoId, DateTime salida, decimal precio)
        {
            var vuelo = new Vuelo 
            { 
                NumeroVuelo = numero, 
                OrigenId = origenId, 
                DestinoId = destinoId, 
                FechaSalida = salida, 
                Precio = precio,
                CapacidadTotal = 150, 
                AsientosDisponibles = 150,
                AerolineaId = 1
            };
            _context.Vuelos.Add(vuelo);
            _context.SaveChanges();
            Console.WriteLine(" Vuelo registrado con éxito.");
        }
    }
}