using SistemaTiquetesAereos.Data;
using SistemaTiquetesAereos.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

var services = new ServiceCollection();
services.AddDbContext<AppDbContext>();
services.AddScoped<GestionService>();
services.AddScoped<ReporteService>();
var sp = services.BuildServiceProvider();

var gestion = sp.GetRequiredService<GestionService>();
var reportes = sp.GetRequiredService<ReporteService>();

while (true)
{
    Console.WriteLine("\n--- MENU PRINCIPAL ---");
    Console.WriteLine("1. Registrar Aerolinea   2. Registrar Cliente");
    Console.WriteLine("3. Registrar Vuelo       4. Vender Tiquete");
    Console.WriteLine("5. Ver Vuelos            6. Reporte Ocupacion");
    Console.WriteLine("7. Salir");
    Console.Write("Seleccione: ");
    var opt = Console.ReadLine();

    if (opt == "7") break;

    switch (opt)
    {
        case "1":
            Console.Write("Nombre Aerolinea: ");
            gestion.RegistrarAerolinea(Console.ReadLine() ?? "");
            break;
        case "2":
            Console.Write("Documento: "); 
            string doc = Console.ReadLine() ?? "";
            Console.Write("Nombre: "); 
            string n = Console.ReadLine() ?? "";
            Console.Write("Email: "); 
            string e = Console.ReadLine() ?? "";
            gestion.RegistrarCliente(doc, n, e); 
            break;
        case "3":
            gestion.ListarAeropuertos();
            Console.Write("Numero Vuelo: "); string nv = Console.ReadLine() ?? "";
            Console.Write("ID Origen: "); int o = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("ID Destino: "); int d = int.Parse(Console.ReadLine() ?? "0");
            Console.Write("Precio: "); decimal p = decimal.Parse(Console.ReadLine() ?? "0");
            gestion.RegistrarVuelo(nv, o, d, p);
            break;
        case "4":
            gestion.ListarVuelos();
            Console.Write("ID Vuelo: "); int iv = int.Parse(Console.ReadLine() ?? "0");
            gestion.ListarClientes();
            Console.Write("ID Cliente: "); int ic = int.Parse(Console.ReadLine() ?? "0");
            gestion.VenderTiquete(iv, ic);
            break;
        case "5":
            gestion.ListarVuelos();
            break;
        case "6":
            reportes.MostrarVuelosMasOcupados();
            break;
    }
    Console.WriteLine("\nPresione una tecla...");
    Console.ReadKey();
}