namespace SistemaTiquetesAereos.Data
{
    public class Equipaje
    {
        public int Id { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public double Peso { get; set; }
        public decimal Recargo { get; set; }
        public int TiqueteId { get; set; }
        public Tiquete Tiquete { get; set; } = null!;
    }
}