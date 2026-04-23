using SistemaTiquetesAereos.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        // 1. REGISTRAR AEROLÍNEA
        public void RegistrarAerolinea(string nombre)
        {
            var aerolinea = new Aerolinea { Nombre = nombre };
            _context.Aerolineas.Add(aerolinea);
            _context.SaveChanges();
            Console.WriteLine($" Aerolínea '{nombre}' registrada con éxito.");
        }

        // 2. LISTAR AEROPUERTOS (Para saber qué IDs usar)
        public void ListarAeropuertos()
        {
            var aeropuertos = _context.Aeropuertos.ToList();
            if (!aeropuertos.Any())
            {
                Console.WriteLine(" No hay aeropuertos en la base de datos. Agrégalos por MySQL primero.");
                return;
            }

            Console.WriteLine("\n--- Aeropuertos Disponibles ---");
            foreach (var a in aeropuertos)
            {
                Console.WriteLine($"ID: {a.Id} | {a.Nombre} ({a.Ciudad}, {a.Pais})");
            }
        }

        // 3. REGISTRAR VUELO
        public void RegistrarVuelo(string numero, int origenId, int destinoId, DateTime salida, decimal precio)
        {
            // Validar que los aeropuertos existan antes de intentar guardar
            var origenExiste = _context.Aeropuertos.Any(a => a.Id == origenId);
            var destinoExiste = _context.Aeropuertos.Any(a => a.Id == destinoId);

            if (!origenExiste || !destinoExiste)
            {
                Console.WriteLine("Error: Uno de los IDs de aeropuerto no existe.");
                return;
            }

            var vuelo = new Vuelo 
            { 
                NumeroVuelo = numero, 
                OrigenId = origenId, 
                DestinoId = destinoId, 
                FechaSalida = salida, 
                Precio = precio,
                CapacidadTotal = 150,       // Valor estándar
                AsientosDisponibles = 150,  // Inicialmente todos libres
                AerolineaId = 1             // Asumimos que la primera aerolínea tiene ID 1
            };

            _context.Vuelos.Add(vuelo);
            _context.SaveChanges();
            Console.WriteLine($"Vuelo {numero} registrado con éxito.");
        }

        // 4. LISTAR VUELOS (Con detalles de aeropuertos)
        public void ListarVuelos()
        {
            // .Include carga los datos de las tablas relacionadas (JOIN)
            var vuelos = _context.Vuelos
                .Include(v => v.Origen)
                .Include(v => v.Destino)
                .ToList();

            if (!vuelos.Any())
            {
                Console.WriteLine("No hay vuelos registrados actualmente.");
                return;
            }

            Console.WriteLine("\n--- Lista de Vuelos Programados ---");
            foreach (var v in vuelos)
            {
                Console.WriteLine($"Vuelo: {v.NumeroVuelo} | Origen: {v.Origen.Nombre} -> Destino: {v.Destino.Nombre}");
                Console.WriteLine($"   Fecha: {v.FechaSalida} | Precio: ${v.Precio} | Asientos: {v.AsientosDisponibles}/{v.CapacidadTotal}");
                Console.WriteLine("---------------------------------------------------------");
            }
        }
    }
}