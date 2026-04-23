using System;

namespace SistemaTiquetesAereos.Data
{
    public class Tiquete
    {
        public int Id { get; set; }
        public int VueloId { get; set; }
        public Vuelo Vuelo { get; set; } = null!;
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; } = null!;
        public DateTime FechaCompra { get; set; }
    }
}