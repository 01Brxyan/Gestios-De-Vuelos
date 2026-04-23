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

        public void RegistrarAerolinea(string nombre)
        {
            var aerolinea = new Aerolinea { Nombre = nombre };
            _context.Aerolineas.Add(aerolinea);
            _context.SaveChanges();
            Console.WriteLine("SUCCESS: Aerolinea registrada.");
        }

        public void RegistrarCliente(string documento, string nombre, string email)
        {
            var cliente = new Cliente 
            { 
                Documento = documento, 
                Nombre = nombre, 
                Email = email 
            };
            _context.Clientes.Add(cliente);
            _context.SaveChanges();
            Console.WriteLine($"SUCCESS: Cliente {nombre} registrado.");
        }

        public void RegistrarVuelo(string num, int oId, int dId, decimal precio)
        {
            var vuelo = new Vuelo 
            { 
                NumeroVuelo = num, 
                OrigenId = oId, 
                DestinoId = dId, 
                Precio = precio, 
                FechaSalida = DateTime.Now.AddDays(7),
                AerolineaId = 1,
                CapacidadTotal = 150,
                AsientosDisponibles = 150
            };
            _context.Vuelos.Add(vuelo);
            _context.SaveChanges();
            Console.WriteLine("SUCCESS: Vuelo programado.");
        }

        public void VenderTiquete(int vueloId, int clienteId)
        {
            var vuelo = _context.Vuelos.Find(vueloId);
            
            if (vuelo == null || vuelo.AsientosDisponibles <= 0) {
                Console.WriteLine("ERROR: Vuelo no disponible.");
                return;
            }

            var tiquete = new Tiquete 
            { 
                VueloId = vueloId, 
                ClienteId = clienteId, 
                FechaCompra = DateTime.Now 
            };

            vuelo.AsientosDisponibles--;
            _context.Tiquetes.Add(tiquete);
            _context.SaveChanges();
            Console.WriteLine("SUCCESS: Tiquete vendido.");
        }

        public void ListarVuelos()
        {
            var vuelos = _context.Vuelos.Include(v => v.Origen).Include(v => v.Destino).ToList();
            foreach (var v in vuelos)
            {
                Console.WriteLine($"ID: {v.Id} | {v.NumeroVuelo} | {v.Origen?.Nombre} -> {v.Destino?.Nombre} | Disponibles: {v.AsientosDisponibles}");
            }
        }

        public void ListarClientes()
        {
            var clientes = _context.Clientes.ToList();
            foreach (var c in clientes) 
                Console.WriteLine($"ID: {c.Id} | Doc: {c.Documento} | {c.Nombre}");
        }

        public void ListarAeropuertos()
        {
            var lista = _context.Aeropuertos.ToList();
            foreach (var a in lista) 
                Console.WriteLine($"ID: {a.Id} | {a.Nombre} ({a.Ciudad})");
        }
    }
}