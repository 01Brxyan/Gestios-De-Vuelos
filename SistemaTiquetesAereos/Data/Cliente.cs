namespace SistemaTiquetesAereos.Data
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Documento { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        
        public List<Reserva> Reservas { get; set; } = new();
    }
}