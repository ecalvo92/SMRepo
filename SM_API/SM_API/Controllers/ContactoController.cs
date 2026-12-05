using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SM_API.Models;
using SM_API.Services;

namespace SM_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ContactoController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {

        [HttpGet]
        [Route("ConsultarSolicitudesChat")]
        public IActionResult ConsultarSolicitudesChat()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdUsuario", _password.ObtenerConsecutivoToken());
            parametros.Add("@IdRol", _password.ObtenerRolToken());

            var response = context.Query<SolicitudChatResponseModel>("sp_ConsultarSolicitudesAbiertas", parametros);

            if (!response.Any())
                return NotFound("No se encontraron solicitudes abiertas en este momento");

            return Ok(response);
        }

        [HttpGet]
        [Route("ConsultarMensajes")]
        public IActionResult ConsultarMensajes(int idSolicitud)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdSolicitud", idSolicitud);
            parametros.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var acceso = context.QuerySingle<int>("sp_ValidarAccesoSolicitud", parametros);

            if (acceso == 0)
                return Forbid();

            var parametrosMensaje = new DynamicParameters();
            parametrosMensaje.Add("@IdSolicitud", idSolicitud);

            var response = context.Query<MensajeResponseModel>("sp_ConsultarMensajes", parametrosMensaje).ToList();

            if (!response.Any())
                return NotFound("No se encontraron mensajes en el historial");

            return Ok(response);
        }

        

    }
}
