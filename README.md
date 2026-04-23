Sistema de Gestión de Tiquetes Aéreos
Este proyecto es una aplicación de consola desarrollada en C# utilizando Entity Framework Core. El sistema permite gestionar aerolíneas, clientes, vuelos y la venta de tiquetes, interactuando directamente con una base de datos MySQL.

Estructura del Proyecto
El código está organizado bajo el patrón de arquitectura por capas para separar la lógica de datos de la lógica de negocio:

Data/: Contiene el contexto de la base de datos (AppDbContext.cs) y los modelos de datos (Aerolinea, Aeropuerto, Vuelo, Cliente, Tiquete).

Services/: Contiene la lógica de negocio principal.

GestionService.cs: Maneja el registro de datos y transacciones de venta.

ReporteService.cs: Genera estadísticas de ocupación de los vuelos.

Program.cs: Punto de entrada de la aplicación que gestiona el menú interactivo.