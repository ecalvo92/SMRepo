using System.ComponentModel.DataAnnotations;

namespace SM_API.Models
{
    public class RegistrarSolicitudUsuarioModel
    {
        [Required]
        public string titulo { get; set; } = string.Empty;
        [Required]
        public string descripcion { get; set; } = string.Empty;
    }
}
