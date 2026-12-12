using System.ComponentModel.DataAnnotations;

namespace SM_API.Models
{
    public class AtenderSolicitudModel
    {
        [Required]
        public int IdSolicitud { get; set; }
        [Required]
        public string Solucion { get; set; } = string.Empty;
    }
}
