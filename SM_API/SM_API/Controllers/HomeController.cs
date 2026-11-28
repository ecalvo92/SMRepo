using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SM_API.Models;
using SM_API.Services;

namespace SM_API.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class HomeController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {
        [HttpPost]
        [Route("Login")]
        public IActionResult Login(LoginRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@CorreoElectronico", model.CorreoElectronico);

            var response = context.QueryFirstOrDefault<UsuarioResponseModel>("sp_IniciarSesionUsuario", parametros);

            if (response == null || !BCrypt.Net.BCrypt.Verify(model.Contrasenna, response.Contrasenna))
                return NotFound("No se validó la información correctamente");

            response.Contrasenna = string.Empty;
            response.Token = _password.GenerarToken(response.IdUsuario, response.IdRol, response.NombreCompleto);

            return Ok(response);
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(RegisterRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@Identificacion", model.Identificacion);
            parametros.Add("@NombreCompleto", model.NombreCompleto);
            parametros.Add("@CorreoElectronico", model.CorreoElectronico);
            parametros.Add("@Contrasenna", model.Contrasenna);

            var response = context.Execute("sp_RegistroUsuarios", parametros);

            if (response <= 0)
                return UnprocessableEntity("No se registró la información correctamente");

            return Ok("Se registró la información correctamente");
        }

        [HttpPost]
        [Route("ForgotPassword")]
        public IActionResult ForgotPassword(ForgotRequestModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@Identificacion", model.Identificacion);

            var response = context.QueryFirstOrDefault<UsuarioResponseModel>("sp_ConsultarIdentificacion", parametros);

            if (response == null)
                return NotFound("No se validó la información correctamente");

            var horas = 1;
            var usuarioId = _password.Cifrar(response.IdUsuario.ToString(), TimeSpan.FromHours(horas));
            var linkRecuperacion = _configuration.GetValue<string>("ConnectionStrings:UrlRecuperacion") + usuarioId;

            var html = System.IO.File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Template", "RecuperarAcceso.html"))
                .Replace("{{NOMBRE}}", System.Net.WebUtility.HtmlEncode(response.NombreCompleto))
                .Replace("{{LINK}}", System.Net.WebUtility.HtmlEncode(linkRecuperacion))
                .Replace("{{HORAS}}", horas.ToString());

            _password.EnviarCorreo(response.CorreoElectronico, "Recuperación de Acceso", html);

            return Ok(response);
        }

        [HttpPut]
        [Route("ChangePassword")]
        public IActionResult ChangePassword(ChangePasswordRequestModel model)
        {
            string usuarioId = _password.Descifrar(model.UsuarioId);

            if (string.IsNullOrEmpty(usuarioId))
                return BadRequest("El enlace no es válido o ya expiró");

            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@UsuarioId", usuarioId);
            parametros.Add("@Contrasenna", model.ContrasennaNueva);

            var response = context.Execute("sp_ActualizarContrasenna", parametros);

            if (response <= 0)
                return UnprocessableEntity("No se actualizó la información correctamente");

            return Ok("Se actualizó la información correctamente");
        }
    }
}
