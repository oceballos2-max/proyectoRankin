using Microsoft.EntityFrameworkCore;

namespace proyectoRankin.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Heroe> Heroes { get; set; }
        public DbSet<Jugador> Jugadores { get; set; }
        public DbSet<EstadisticaJugador> EstadisticasJugadores { get; set; }
    }
}