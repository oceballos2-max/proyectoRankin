using System.ComponentModel.DataAnnotations;

namespace proyectoRankin.Data
{
    public class Heroe
    {
        [Key]
        public int IdHeroe { get; set; }
        [Required]
        public string NombreHeroe { get; set; } = string.Empty;
        [Required]
        public string RolClase { get; set; } = string.Empty; 
        public string Descripcion { get; set; } = string.Empty;
    }
}