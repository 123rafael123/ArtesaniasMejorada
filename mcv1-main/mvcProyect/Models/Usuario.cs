using System.ComponentModel.DataAnnotations;

namespace mvcProyect.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
        [Required] 
        public string NombreCompleto { get; set; } = string.Empty;
        public string rol { get; set; } = "Usuario";
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public bool Activo { get; set; } = true;
    }
}
