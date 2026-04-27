using SistemaTiquetesAereos.Data;
using SistemaTiquetesAereos.Services;
using Microsoft.Extensions.DependencyInjection;

var sp = new ServiceCollection().AddDbContext<AppDbContext>().AddScoped<GestionService>().BuildServiceProvider();
var gs = sp.GetRequiredService<GestionService>();

while (true) {
    Console.Clear();
    Console.WriteLine("==== SISTEMA AEREO ====");
    Console.WriteLine("1. Administrador\n2. Clientes\n3. Salir");
    var p = Console.ReadLine();
    if (p == "3") break;

    if (p == "1") { // SUBMENU ADMIN
        while (true) {
            Console.Clear();
            Console.WriteLine("--- MENU ADMINISTRADOR ---");
            Console.WriteLine("1. Crear Vuelo\n2. Ver Vuelos\n3. Ver Datos de Clientes\n4. Volver");
            var adm = Console.ReadLine();
            if (adm == "4") break;
            if (adm == "1") {
                Console.Write("Num Vuelo: "); string nv = Console.ReadLine()!;
                Console.Write("ID Aerolinea: "); int aid = int.Parse(Console.ReadLine()!);
                Console.Write("ID Origen: "); int oid = int.Parse(Console.ReadLine()!);
                Console.Write("ID Destino: "); int did = int.Parse(Console.ReadLine()!);
                Console.Write("Precio: "); decimal pr = decimal.Parse(Console.ReadLine()!);
                gs.RegistrarVuelo(nv, aid, oid, did, pr);
            }
            else if (adm == "2") { gs.ListarVuelos(); Console.ReadKey(); }
            else if (adm == "3") gs.VerDatosClientes();
        }
    } 
    else if (p == "2") { // SUBMENU CLIENTES
        while (true) {
            Console.Clear();
            Console.WriteLine("--- MENU CLIENTES ---\n1. Registrarse\n2. Loguearse\n3. Volver");
            var cli = Console.ReadLine();
            if (cli == "3") break;
            if (cli == "1") {
                Console.Write("Doc: "); string d = Console.ReadLine()!;
                Console.Write("Nombre: "); string n = Console.ReadLine()!;
                gs.RegistrarCliente(d, n);
            }
            else if (cli == "2") {
                Console.Write("Documento: ");
                var c = gs.Login(Console.ReadLine()!);
                if (c != null) {
                    while (true) {
                        Console.Clear();
                        Console.WriteLine($"--- BIENVENIDO {c.Nombre.ToUpper()} ---");
                        Console.WriteLine("1. Comprar Vuelo\n2. Registrar equipaje\n3. Consultar equipaje por cliente\n4. Consultar equipaje por vuelo\n5. Ver recargos aplicados\n6. Salir");
                        var opt = Console.ReadLine();
                        if (opt == "6") break;
                        if (opt == "1") { gs.ListarVuelos(); Console.Write("ID Vuelo: "); int vi = int.Parse(Console.ReadLine()!); gs.ComprarTiquete(vi, c.Id); }
                        else if (opt == "2") gs.RegistrarEquipajeFlujo(c.Id);
                        else if (opt == "3") gs.ConsultarEquipajePorCliente(c.Id);
                        else if (opt == "4") gs.ConsultarEquipajePorVuelo();
                        else if (opt == "5") gs.VerRecargosAplicados();
                    }
                } else { Console.WriteLine("No existe."); Console.ReadKey(); }
            }
        }
    }
}