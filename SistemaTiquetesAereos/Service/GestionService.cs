using SistemaTiquetesAereos.Data;
using Microsoft.EntityFrameworkCore;

namespace SistemaTiquetesAereos.Services
{
    public class GestionService
    {
        private readonly AppDbContext _context;
        public GestionService(AppDbContext context) => _context = context;

        // --- ADMINISTRADOR ---
        public void RegistrarVuelo(string num, int aid, int oid, int did, decimal pr) {
            try {
                var nuevoVuelo = new Vuelo { 
                    NumeroVuelo = num, AerolineaId = aid, OrigenId = oid, DestinoId = did, 
                    Precio = pr, AsientosDisponibles = 50, CapacidadTotal = 50, FechaSalida = DateTime.Now.AddDays(2) 
                };
                _context.Vuelos.Add(nuevoVuelo);
                _context.SaveChanges();
                Console.WriteLine("\n[EXITO] Vuelo registrado.");
            } catch { Console.WriteLine("\n[ERROR] Verifique que los IDs de Aerolinea/Aeropuertos existan."); }
            Console.ReadKey();
        }

        public void VerDatosClientes() {
            var clientes = _context.Clientes.ToList();
            Console.WriteLine("\n--- DATOS DE CLIENTES ---");
            foreach(var c in clientes) Console.WriteLine($"ID: {c.Id} | Doc: {c.Documento} | Nombre: {c.Nombre}");
            Console.ReadKey();
        }

        // --- CLIENTES - EQUIPAJE ---
        public void RegistrarEquipajeFlujo(int clienteId) {
            Console.Write("\nIngrese ID de su Tiquete: ");
            if (!int.TryParse(Console.ReadLine(), out int tid)) return;

            var tiquete = _context.Tiquetes.FirstOrDefault(t => t.Id == tid && t.ClienteId == clienteId);
            if (tiquete == null) { Console.WriteLine("Tiquete no encontrado."); Console.ReadKey(); return; }

            Console.Write("Cantidad de maletas: "); int cant = int.Parse(Console.ReadLine()!);
            Console.Write("Peso Total (kg): "); double peso = double.Parse(Console.ReadLine()!);

            // Lógica de recargos
            decimal recargoPeso = (peso > 10) ? (decimal)(peso - 10) * 5000 : 0;
            decimal recargoCant = (cant > 1) ? (cant - 1) * 10000 : 0;
            decimal totalR = recargoPeso + recargoCant;

            var nuevoEq = new Equipaje { TiqueteId = tid, Tipo = "General", Peso = peso, Recargo = totalR };
            _context.Equipajes.Add(nuevoEq);
            _context.SaveChanges();

            Console.WriteLine($"\n[EXITO] Equipaje guardado. Recargo total: ${totalR}");
            Console.ReadKey();
        }

        public void ConsultarEquipajePorCliente(int cid) {
            // Buscamos todos los equipajes que pertenezcan a tiquetes de este cliente
            var equipajes = _context.Equipajes
                .Include(e => e.Tiquete)
                .Where(e => e.Tiquete.ClienteId == cid).ToList();

            Console.WriteLine("\n--- MI EQUIPAJE ---");
            if (!equipajes.Any()) Console.WriteLine("No tienes equipaje registrado.");
            else {
                foreach(var e in equipajes) 
                    Console.WriteLine($"Tiquete #{e.TiqueteId} | Peso: {e.Peso}kg | Recargo: ${e.Recargo}");
            }
            Console.ReadKey();
        }

        public void ConsultarEquipajePorVuelo() {
            Console.Write("Ingrese ID del Vuelo: ");
            if (int.TryParse(Console.ReadLine(), out int vid)) {
                var equipajes = _context.Equipajes
                    .Include(e => e.Tiquete)
                    .Where(e => e.Tiquete.VueloId == vid).ToList();
                
                Console.WriteLine($"\n--- EQUIPAJE DEL VUELO {vid} ---");
                foreach(var e in equipajes) 
                    Console.WriteLine($"Tiquete: {e.TiqueteId} | Pasajero ID: {e.Tiquete.ClienteId} | Recargo: ${e.Recargo}");
            }
            Console.ReadKey();
        }

        public void VerRecargosAplicados() {
            decimal total = _context.Equipajes.Sum(e => e.Recargo);
            Console.WriteLine($"\nTOTAL RECARGOS EN EL SISTEMA: ${total}");
            Console.ReadKey();
        }

        // --- GENERAL ---
        public void ListarVuelos() {
            var vuelos = _context.Vuelos.Include(v => v.Origen).Include(v => v.Destino).ToList();
            foreach(var v in vuelos) Console.WriteLine($"ID: {v.Id} | {v.NumeroVuelo} | {v.Origen.Ciudad}->{v.Destino.Ciudad} | ${v.Precio}");
        }

        public void ComprarTiquete(int vid, int cid) {
            var t = new Tiquete { VueloId = vid, ClienteId = cid, FechaCompra = DateTime.Now };
            _context.Tiquetes.Add(t);
            _context.SaveChanges();
            Console.WriteLine($"\n[EXITO] Compra exitosa. Su ID de Tiquete es: {t.Id}");
            Console.ReadKey();
        }

        public Cliente? Login(string d) => _context.Clientes.FirstOrDefault(c => c.Documento == d);
        public void RegistrarCliente(string d, string n) {
            _context.Clientes.Add(new Cliente { Documento = d, Nombre = n, Email = "test@test.com" });
            _context.SaveChanges();
            Console.WriteLine("Cliente registrado."); Console.ReadKey();
        }
    }
}