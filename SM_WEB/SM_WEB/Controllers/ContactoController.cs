using Microsoft.AspNetCore.Mvc;
using SM_WEB.Models;
using System.Net;
using System.Net.Http.Headers;

namespace SM_WEB.Controllers
{
    public class ContactoController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        [HttpGet]
        public IActionResult Chat()
        {
            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Contacto/ConsultarSolicitudesChat";

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var response = client.GetAsync(url).Result;

            ViewBag.UrlHub = _configuration.GetValue<string>("Variables:UrlHub");
            ViewBag.Token = HttpContext.Session.GetString("Token");
            ViewBag.IdUsuario = HttpContext.Session.GetInt32("ConsecutivoUsuario");

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var datos = response.Content.ReadFromJsonAsync<List<SolicitudChatResponseModel>>().Result;
                return View(datos);
            }

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View(new List<SolicitudChatResponseModel>());
        }

        [HttpGet]
        public IActionResult ConsultarMensajes(int idSolicitud)
        {
            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Contacto/ConsultarMensajes?idSolicitud=" + idSolicitud;

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var response = client.GetAsync(url).Result;

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                return Unauthorized();
            }

            if (response.StatusCode == HttpStatusCode.Forbidden)
            {
                return Forbid();
            }

            var json = response.Content.ReadAsStringAsync().Result;
            return Content(json, "application/json");
        }
    }
}
