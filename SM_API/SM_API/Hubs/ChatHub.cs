using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Data.SqlClient;
using SM_API.Models;
using SM_API.Services;
using System.Security.Claims;

namespace SM_API.Hubs
{
    [Authorize]
    public class ChatHub(IConfiguration _configuration, IPasswordService _password) : Hub
    {
        public override async Task OnConnectedAsync()
        {
            var consecutivo = ObtenerConsecutivoToken();
            await Groups.AddToGroupAsync(Context.ConnectionId, $"usuario-{consecutivo}");
            await base.OnConnectedAsync();
        }

        public async Task UnirseASala(int idSolicitud)
        { 
            if(!TieneAcceso(idSolicitud))
                throw new HubException("No tienes acceso a esta sala.");

            await Groups.AddToGroupAsync(Context.ConnectionId, $"solicitud-{idSolicitud}");
        }

        public async Task EnviarMensaje(int idSolicitud, string mensaje)
        {
            if (!TieneAcceso(idSolicitud))
                throw new HubException("No tienes acceso a esta sala.");

            if(await _password.EsConversacionDeportiva(mensaje) == true)
                throw new HubException("No se permiten mensajes deportivos en esta sala.");

            if (await _password.EsConversacionInapropiada(mensaje) == true)
                throw new HubException("No se permiten mensajes inapropiados en esta sala.");

            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parameters = new DynamicParameters();
            parameters.Add("@Mensaje", mensaje);
            parameters.Add("@IdUsuario", ObtenerConsecutivoToken());
            parameters.Add("@IdSolicitud", idSolicitud);

            var idMensaje = context.QuerySingle<int>("sp_RegistrarMensaje", parameters,
                commandType: System.Data.CommandType.StoredProcedure);

            var modelo = new MensajeResponseModel
            {
                IdMensaje = idMensaje,
                Mensaje = mensaje,
                FechaHora = DateTime.UtcNow,
                IdUsuario = ObtenerConsecutivoToken(),
                NombreUsuario = Context.User?.FindFirstValue("NombreCompleto") ?? string.Empty
            };

            await Clients.Group($"solicitud-{idSolicitud}").SendAsync("RecibirMensaje", modelo);

            var notifParams = new DynamicParameters();
            notifParams.Add("@IdSolicitud", idSolicitud);
            notifParams.Add("@IdUsuario", ObtenerConsecutivoToken());

            var otroUsuario = context.QuerySingleOrDefault<int?>("sp_ObtenerInterlocutorSolicitud", notifParams,
                commandType: System.Data.CommandType.StoredProcedure);

            if (otroUsuario.HasValue)
                await Clients.Group($"usuario-{otroUsuario.Value}").SendAsync("NuevoMensaje");
        }

        private int ObtenerConsecutivoToken()
        {
            var valor = Context.User?.FindFirstValue("IdUsuario");
            return int.TryParse(valor, out var id) ? id : 0;
        }

        private bool TieneAcceso(int idSolicitud)
        {
            using var context = new SqlConnection(_configuration.GetValue<string>("ConnectionStrings:DefaultConnection"));

            var parametros = new DynamicParameters();
            parametros.Add("@IdSolicitud", idSolicitud);
            parametros.Add("@IdUsuario", ObtenerConsecutivoToken());

            return context.QuerySingle<int>("sp_ValidarAccesoSolicitud", parametros) > 0;
        }
    }
}
