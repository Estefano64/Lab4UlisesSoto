using System.ComponentModel.DataAnnotations;

namespace Lab4UlisesSoto.DTOs
{
    public class ClienteDto
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public DateTime? FechaCreacion { get; set; }
    }

    public class CreateClienteDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        public string Correo { get; set; } = string.Empty;
    }

    public class UpdateClienteDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        public string Correo { get; set; } = string.Empty;
    }
}