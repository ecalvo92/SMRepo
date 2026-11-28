using Microsoft.AspNetCore.Mvc;
using SM_WEB.Models;
using System.Net;
using System.Net.Http.Headers;

namespace SM_WEB.Controllers
{
    public class SolicitudController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        [HttpGet]
        public IActionResult Bandeja()
        {
            using var client = _httpClient;

            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ConsultarSolicitudesUsuario";
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var response = client.GetAsync(url).Result;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var datos = response.Content.ReadFromJsonAsync<List<SolicitudResponseModel>>().Result;
                return View(datos);
            }

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View(new List<SolicitudResponseModel>());
        }

        [HttpPost]
        public IActionResult CancelarSolicitud(int id)
        {
            using var client = _httpClient;

            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/CancelarSolicitud?id=" + id;
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", HttpContext.Session.GetString("Token"));
            var response = client.DeleteAsync(url).Result;

            var datos = response.Content.ReadAsStringAsync().Result;
            return Json(datos);
        }
    }
}
