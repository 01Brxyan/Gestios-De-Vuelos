using System;

namespace SistemaTiquetesAereos.Data
{
    public class Vuelo
    {
        public int Id { get; set; }
        public string NumeroVuelo { get; set; } = string.Empty; // Usamos este nombre
        public int AerolineaId { get; set; }
        public Aerolinea Aerolinea { get; set; } = null!;
        public int OrigenId { get; set; }
        public Aeropuerto Origen { get; set; } = null!;
        public int DestinoId { get; set; }
        public Aeropuerto Destino { get; set; } = null!;
        public DateTime FechaSalida { get; set; }
        public decimal Precio { get; set; }

        // AGREGA ESTAS DOS LÍNEAS PARA EL REPORTE:
        public int CapacidadTotal { get; set; }
        public int AsientosDisponibles { get; set; }
    }
}