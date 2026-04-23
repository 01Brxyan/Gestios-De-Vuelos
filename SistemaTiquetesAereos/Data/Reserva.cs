namespace SistemaTiquetesAereos.Data
{
    public class Reserva
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;

        public int VueloId { get; set; }
        public Vuelo Vuelo { get; set; } = null!;

        public int CantidadAsientos { get; set; }
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Confirmada, Cancelada

        // Relaciones 1:1 opcionales
        public Tiquete? Tiquete { get; set; }
        public Pago? Pago { get; set; }
    }
}