using SistemaTiquetesAereos.Data;
using SistemaTiquetesAereos.Services;
using Microsoft.Extensions.DependencyInjection;
using System;

var services = new ServiceCollection();
services.AddDbContext<AppDbContext>();
services.AddScoped<GestionService>();
services.AddScoped<ReporteService>(); 
var serviceProvider = services.BuildServiceProvider();

var gestion = serviceProvider.GetRequiredService<GestionService>();

bool salir = false;
while (!salir)
{
    Console.WriteLine("\n=== SISTEMA DE TIQUETES AÉREOS ===");
    Console.WriteLine("1. Registrar Aerolínea");
    Console.WriteLine("2. Registrar Vuelo");
    Console.WriteLine("3. Salir");
    Console.Write("Seleccione una opción: ");

    string opcion = Console.ReadLine() ?? "";

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre de la aerolínea: ");
            string nombre = Console.ReadLine() ?? "";
            gestion.RegistrarAerolinea(nombre);
            break;
        case "2":
    Console.WriteLine("\n--- REGISTRO DE VUELO ---");
    
    // 1. Mostrar aeropuertos para que el usuario sepa qué IDs usar
    gestion.ListarAeropuertos(); 

    Console.Write("\nNúmero de Vuelo (ej: AV101): ");
    string numV = Console.ReadLine() ?? "";

    Console.Write("ID Aeropuerto Origen: ");
    if (!int.TryParse(Console.ReadLine(), out int idOrigen)) idOrigen = 0;

    Console.Write("ID Aeropuerto Destino: ");
    if (!int.TryParse(Console.ReadLine(), out int idDestino)) idDestino = 0;

    Console.Write("Precio del tiquete: ");
    if (!decimal.TryParse(Console.ReadLine(), out decimal precioV)) precioV = 0;

    // Ejecutar el registro
    try {
        gestion.RegistrarVuelo(numV, idOrigen, idDestino, DateTime.Now.AddDays(7), precioV);
    } catch (Exception ex) {
        Console.WriteLine($"❌ Error al registrar: {ex.Message}");
    }
    break;
        case "3":
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}