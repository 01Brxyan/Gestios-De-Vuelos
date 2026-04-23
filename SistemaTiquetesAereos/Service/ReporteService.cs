using SistemaTiquetesAereos.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;

namespace SistemaTiquetesAereos.Services // Asegúrate que diga .Services con 's' al final
{
    public class ReporteService
    {
        private readonly AppDbContext _context;

        public ReporteService(AppDbContext context)
        {
            _context = context;
        }

        public void MostrarVuelosMasOcupados()
        {
            var reporte = _context.Vuelos
                .Select(v => new {
                    v.NumeroVuelo, // Antes decía Codigo, lo cambiamos a NumeroVuelo
                    Ocupacion = v.CapacidadTotal - v.AsientosDisponibles,
                    Porcentaje = v.CapacidadTotal > 0 
                        ? ((double)(v.CapacidadTotal - v.AsientosDisponibles) / v.CapacidadTotal) * 100 
                        : 0
                })
                .OrderByDescending(v => v.Porcentaje)
                .ToList();

            Console.WriteLine("\n--- Vuelos con Mayor Ocupación ---");
            foreach (var item in reporte)
            {
                Console.WriteLine($"Vuelo: {item.NumeroVuelo} | Ocupación: {item.Porcentaje:F2}%");
            }
        }
    }
}