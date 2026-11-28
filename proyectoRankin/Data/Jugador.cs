using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proyectoRankin.Data
{
    public class Jugador
    {
        [Key]
        public int IdJugador { get; set; }
        [Required]
        public string NameTag { get; set; } = string.Empty;
        public string Rango { get; set; } = "Sin clasificar";
        public DateTime UltimaSincronizacion { get; set; } = DateTime.Now;

        public int? IdHeroePrincipal { get; set; }
        [ForeignKey("IdHeroePrincipal")]
        public Heroe? HeroePrincipal { get; set; }

        public EstadisticaJugador? Estadistica { get; set; }
    }
}