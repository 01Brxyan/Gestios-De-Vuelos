namespace SistemaTiquetesAereos.Data
{
    public class Pago
    {
        public int Id { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; } = DateTime.Now;
        public string Estado { get; set; } = "Pendiente"; // Pendiente, Pagado, Rechazado

        public int ReservaId { get; set; }
        public Reserva Reserva { get; set; } = null!;
    }
}