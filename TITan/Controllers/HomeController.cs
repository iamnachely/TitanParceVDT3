using System.Data.SqlClient;
using System.Diagnostics;
using System.Security.Claims;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using TITan.Models;

namespace TITan.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _config;

        public HomeController(ILogger<HomeController> logger, IConfiguration config)
        {
            _logger = logger;
            _config = config;
        }




        public async Task<IActionResult> Index()
        {
            string userName = User.Identity?.Name;
            string nombreUsuario = userName;

            using var connection = new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            // Obtener nombre desde la base de datos
            var query = @"SELECT nombre FROM usuario WHERE userName = @userName";
            var nombreDesdeDb = await connection.QueryFirstOrDefaultAsync<string>(query, new { userName });
            if (!string.IsNullOrEmpty(nombreDesdeDb))
            {
                nombreUsuario = nombreDesdeDb;
            }

            // Asignar valores a la sesión
            HttpContext.Session.SetString("UserName", userName ?? "");
            HttpContext.Session.SetString("NombreUsuario", nombreUsuario ?? "");
            HttpContext.Session.SetString("Rol", "Administrador"); // aquí puedes obtener dinámicamente el rol si lo deseas

            // Verifica si existe imagen personalizada
            string nombreImagen = "img.jpg";
            var rutaImagen = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes", $"{userName}.jpg");
            if (System.IO.File.Exists(rutaImagen))
            {
                nombreImagen = $"{userName}.jpg";
            }

            // Obtener cantidad de circuitos cargados
            var cantidadCircuitos = await connection.ExecuteScalarAsync<int>(@"
        SELECT COUNT(*) 
        FROM [ParceVDT].[dbo].[servicio]
        WHERE id_tipo_servicio = 'CIRCUITO'");

            // Asignar a ViewBag
            ViewBag.UserName = userName;
            ViewBag.NombreUsuario = nombreUsuario;
            ViewBag.RolUsuario = "Administrador";
            ViewBag.NombreImagen = nombreImagen;
            ViewBag.CantidadCircuitos = cantidadCircuitos;

            return View();
        }






        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        /// <summary>
        /// Obtiene el nombre de usuario, dominio y correo desde Azure AD
        /// </summary>
        public static UserAzureAD GetUserOnAzureAd(ClaimsPrincipal user)
        {
            var preferredUsernameClaim = user.Claims.FirstOrDefault(c => c.Type.Equals("preferred_username"));
            if (preferredUsernameClaim != null)
            {
                return new UserAzureAD
                {
                    user_name = user.Claims.FirstOrDefault(p => p.Type.Equals("name")).Value,
                    user_email = preferredUsernameClaim.Value,
                    user_domain = string.Format(@"cpiccr\{0}", preferredUsernameClaim.Value.Split('@')[0])
                };
            }
            return null;
        }
        [HttpPost]
        public async Task<IActionResult> SubirImagen(IFormFile imagen, string userName)
        {
            if (imagen != null && !string.IsNullOrEmpty(userName))
            {
                string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "imagenes");
                string rutaFinal = Path.Combine(carpeta, $"{userName}.jpg");

                if (System.IO.File.Exists(rutaFinal))
                {
                    System.IO.File.Delete(rutaFinal);
                }

                using (var stream = new FileStream(rutaFinal, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }

                TempData["AlertaTipo"] = "success";
                TempData["AlertaMensaje"] = "Imagen actualizada correctamente.";
            }

            return RedirectToAction("Index");
        }

    }
}
