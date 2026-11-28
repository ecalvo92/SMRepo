namespace SM_API.Models
{
    public class UsuarioResponseModel
    {
        public int IdUsuario { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string CorreoElectronico { get; set; } = string.Empty;
        public bool Estado { get; set; }
        public string Contrasenna { get; set; } = string.Empty;
        public short IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
