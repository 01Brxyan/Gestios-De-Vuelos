namespace SistemaTiquetesAereos.Data;

public class Vuelo
{
    public int Id { get; set; }
    public string NumeroVuelo { get; set; } = string.Empty;
    public int AerolineaId { get; set; }
    public Aerolinea Aerolinea { get; set; } = null!;
    public int OrigenId { get; set; }
    public Aeropuerto Origen { get; set; } = null!;
    public int DestinoId { get; set; }
    public Aeropuerto Destino { get; set; } = null!;
    public DateTime FechaSalida { get; set; }
    public decimal Precio { get; set; }
    public int CapacidadTotal { get; set; } = 150;
    public int AsientosDisponibles { get; set; } = 150;
}