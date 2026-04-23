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
            Console.Write("Número de vuelo: ");
            string num = Console.ReadLine() ?? "";
            // Nota: Aquí faltaría pedir los IDs de origen/destino para completar el registro real
            Console.WriteLine("Funcionalidad de registro de vuelo lista para conectar.");
            break;
        case "3":
            salir = true;
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}