Sistema de Gestión de Tiquetes Aéreos
Este proyecto es una aplicación de consola desarrollada en C# utilizando Entity Framework Core. El sistema permite gestionar aerolíneas, clientes, vuelos y la venta de tiquetes, interactuando directamente con una base de datos MySQL.

Estructura del Proyecto
El código está organizado bajo el patrón de arquitectura por capas para separar la lógica de datos de la lógica de negocio:

Data/: Contiene el contexto de la base de datos (AppDbContext.cs) y los modelos de datos (Aerolinea, Aeropuerto, Vuelo, Cliente, Tiquete).

Services/: Contiene la lógica de negocio principal.

GestionService.cs: Maneja el registro de datos y transacciones de venta.

ReporteService.cs: Genera estadísticas de ocupación de los vuelos.

Program.cs: Punto de entrada de la aplicación que gestiona el menú interactivo.

Funcionalidades Principales
Gestión de Clientes: Registro de pasajeros con documento, nombre y correo electrónico.

Programación de Vuelos: Creación de rutas vinculando aeropuertos de origen y destino, definiendo precios y capacidad.

Sistema de Ventas: Proceso transaccional que crea un tiquete y descuenta automáticamente un asiento de la disponibilidad del vuelo.

Reportes: Cálculo en tiempo real del porcentaje de ocupación basado en la relación entre capacidad total y asientos vendidos.

Funcionalidades Principales
Gestión de Clientes: Registro de pasajeros con documento, nombre y correo electrónico.

Programación de Vuelos: Creación de rutas vinculando aeropuertos de origen y destino, definiendo precios y capacidad.

Sistema de Ventas: Proceso transaccional que crea un tiquete y descuenta automáticamente un asiento de la disponibilidad del vuelo.

Reportes: Cálculo en tiempo real del porcentaje de ocupación basado en la relación entre capacidad total y asientos vendidos.

Prompts para profundizar con la IA
Si deseas ampliar el conocimiento sobre las tecnologías usadas en este proyecto, puedes utilizar los siguientes prompts en tu chat con la IA:

Sobre Entity Framework Core
"Explica cómo funciona el seguimiento de entidades (Change Tracking) en Entity Framework Core y cómo afecta el rendimiento al usar el método SaveChanges() en un sistema de ventas."

Sobre Arquitectura
"¿Cómo podría implementar el patrón Repository en este proyecto de tiquetes para separar aún más la lógica de acceso a datos del servicio GestionService?"

Sobre SQL y Relaciones
"Explica la diferencia entre .Include() y .ThenInclude() en LINQ y en qué casos debería usarlos para consultar vuelos con sus aerolíneas y tiquetes relacionados."

Sobre Lógica de Negocio
"¿Cómo puedo modificar el método VenderTiquete para asegurar que sea una transacción atómica, evitando que dos usuarios compren el último asiento al mismo tiempo (Race Condition)?"

Sobre Extensiones
"Sugiere una estructura de base de datos para manejar escalas en los vuelos. ¿Cómo cambiarían las relaciones entre las tablas Vuelos y Aeropuertos?"