using Microsoft.AspNetCore.Mvc;
using SM_WEB.Models;
using System.Net;
using System.Net.Http.Headers;

namespace SM_WEB.Controllers
{
    public class HomeController(HttpClient _httpClient, IConfiguration _configuration) : Controller
    {
        #region Inicio de Sesión

        [HttpGet]
        public IActionResult Login()
        {
            HttpContext.Session.Clear();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginRequestModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Home/Login";

            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var datos = response.Content.ReadFromJsonAsync<UsuarioResponseModel>().Result;

                HttpContext.Session.SetInt32("Autenticado", 1);
                HttpContext.Session.SetInt32("ConsecutivoUsuario", datos!.IdUsuario);
                HttpContext.Session.SetString("Nombre", datos!.NombreCompleto);
                HttpContext.Session.SetString("Rol", datos!.NombreRol);
                HttpContext.Session.SetString("Token", datos!.Token);
                HttpContext.Session.SetInt32("ConsecutivoRol", datos!.IdRol);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View();
        }

        #endregion

        #region Registro de Usuarios

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(RegisterRequestModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            //Hacer un hash de la contraseña
            model.Contrasenna = BCrypt.Net.BCrypt.HashPassword(model.Contrasenna);

            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Home/Register";

            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
                return RedirectToAction("Login", "Home");

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View();
        }

        #endregion

        #region Recuperar la Contraseña

        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ForgotPassword(ForgotRequestModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Home/ForgotPassword";

            var response = client.PostAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
                return RedirectToAction("Login", "Home");

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View();
        }

        #endregion

        #region Cambiar la Contraseña

        [HttpGet]
        public IActionResult ChangePassword(string id)
        {
            HttpContext.Session.SetString("UsuarioId", id);
            return View();
        }

        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordRequestModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string usuarioId = HttpContext.Session.GetString("UsuarioId")!;

            if (string.IsNullOrEmpty(usuarioId))
                ViewBag.Mensaje = "El enlace no es válido o ya expiró";

            model.UsuarioId = usuarioId;
            //Hacer un hash de la contraseña nueva y de la confirmación
            model.ContrasennaNueva = BCrypt.Net.BCrypt.HashPassword(model.ContrasennaNueva);
            model.ConfirmarContrasenna = BCrypt.Net.BCrypt.HashPassword(model.ConfirmarContrasenna);

            using var client = _httpClient;
            var url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Home/ChangePassword";

            var response = client.PutAsJsonAsync(url, model).Result;

            if (response.StatusCode == HttpStatusCode.OK)
                return RedirectToAction("Login", "Home");

            ViewBag.Mensaje = response.Content.ReadAsStringAsync().Result;
            return View();
        }

        #endregion

        [HttpGet]
        public IActionResult CerrarSesion()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Home");
        }

        [HttpGet]
        public IActionResult Index()
        {
            using var client = _httpClient;
            var url = string.Empty;

            if(HttpContext.Session.GetInt32("ConsecutivoRol") == 1)
                url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ConsultarSolicitudesUsuario";
            else
                url = _configuration.GetValue<string>("Variables:ApiBaseUrl") + "Solicitud/ConsultarSolicitudesAdmin";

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
    }
}
