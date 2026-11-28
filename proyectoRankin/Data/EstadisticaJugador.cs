using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyectoRankin.Data
{
    public class EstadisticaJugador
    {
        [Key]
        public int IdEstadistica { get; set; }
        public int IdJugador { get; set; }
        [ForeignKey("IdJugador")]
        public Jugador? Jugador { get; set; }

        public int Kills { get; set; }
        public int Deaths { get; set; }
        public double KdRatio { get; set; }
        public int HorasJugadas { get; set; }
    }
}