namespace SistemaTiquetesAereos.Data
{
    public class Tiquete
    {
        public int Id { get; set; }
        public string CodigoUnico { get; set; } = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        public DateTime FechaEmision { get; set; } = DateTime.Now;

        public int ReservaId { get; set; }
        public Reserva Reserva { get; set; } = null!;
    }
}