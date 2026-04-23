namespace SistemaTiquetesAereos.Data
{
    public class Aerolinea
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activa { get; set; } = true;

        // Relación: Una aerolínea tiene muchos vuelos
        public List<Vuelo> Vuelos { get; set; } = new();
    }
}