using System.ComponentModel.DataAnnotations;

namespace SM_WEB.Models
{
    public class AtenderSolicitudModel
    {
        [Required]
        public int IdSolicitud { get; set; }
        [Required]
        public string Solucion { get; set; } = string.Empty;
    }
}
