using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SM_API.Models;
using SM_API.Services;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

namespace SM_API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudController(IConfiguration _configuration, IPasswordService _password) : ControllerBase
    {
        [HttpGet]
        [Route("ConsultarSolicitudesUsuario")]
        public IActionResult ConsultarSolicitudesUsuario()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var response = context.Query<SolicitudResponseModel>("sp_ConsultarSolicitudesUsuario", parametros);

            if (!response.Any())
                return NotFound("No se encontraron solicitudes registradas");

            return Ok(response);
        }

        [HttpGet]
        [Route("ConsultarSolicitudesAdmin")]
        public IActionResult ConsultarSolicitudesAdmin()
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdUsuario", _password.ObtenerConsecutivoToken());

            var response = context.Query<SolicitudResponseModel>("sp_ConsultarSolicitudesAdmin", parametros);

            if (!response.Any())
                return NotFound("No se encontraron solicitudes registradas");

            return Ok(response);
        }

        [HttpDelete]
        [Route("CancelarSolicitud")]
        public IActionResult CancelarSolicitud(int id)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdSolicitud", id);
            parametros.Add("@IdUsuarioRegular", _password.ObtenerConsecutivoToken());

            var response = context.Execute("sp_CancelarSolicitud", parametros);

            if (response <= 0)
                return UnprocessableEntity("No se canceló su solicitud correctamente");

            return Ok("Se canceló su solicitud correctamente");
        }

        [HttpPost]
        [Route("RegistrarSolicitud")]
        public IActionResult RegistrarSolicitud(RegistrarSolicitudUsuarioModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@Titulo", model.titulo);
            parametros.Add("@Descripcion", model.descripcion);
            parametros.Add("@IdUsuarioRegular", _password.ObtenerConsecutivoToken());

            var response = context.QuerySingle<int>("sp_RegistroSolicitud", parametros);

            if (response <= 0)
                return UnprocessableEntity("No se registró su solicitud correctamente");

            return Ok(response);
        }

        [HttpPut]
        [Route("AtenderSolicitud")]
        public IActionResult AtenderSolicitud(AtenderSolicitudModel model)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdSolicitud", model.IdSolicitud);
            parametros.Add("@IdUsuarioAdmin", _password.ObtenerConsecutivoToken());
            parametros.Add("@Solucion", model.Solucion);

            var response = context.Execute("sp_AtenderSolicitud", parametros);

            if (response <= 0)
                return UnprocessableEntity("No se actualizó su solicitud correctamente");

            return Ok(response);
        }
    }
}
