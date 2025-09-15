using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;
using Dapper;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

public class Usuario2Controller : Controller
{
    private readonly IConfiguration _configuration;
    private readonly string _connectionString;
    private readonly string _uploadPath = "wwwroot/uploads"; // Ruta de ejemplo para guardar imágenes

    public Usuario2Controller(IConfiguration configuration)
    {
        _configuration = configuration;
        _connectionString = _configuration.GetConnectionString("DefaultConnection");
    }

    // GET: Listado de usuarios
    public async Task<IActionResult> Index()
    {
        using var connection = new SqlConnection(_connectionString);
        var query = @"SELECT codigoUsuario, nombre, apellido, telefono, clave, imagen, activo, rol, email, userName,
                             Auth2FAValidator, Auth2FACode, SecurityStamp, correoAD, contrasena
                      FROM [ViajeVDT].[dbo].[usuario]";
        IEnumerable<Usuario2ViewModel> usuarios = await connection.QueryAsync<Usuario2ViewModel>(query);
        return View(usuarios);
    }

    // POST: Crear un nuevo usuario desde el modal
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Usuario2ViewModel model, IFormFile Imagen)
    {
        try
        {
            if (Imagen != null && Imagen.Length > 0)
            {
                string folder = Path.Combine("wwwroot", "uploads");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string nombreArchivo = Path.GetFileName(Imagen.FileName);
                string rutaCompleta = Path.Combine(folder, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await Imagen.CopyToAsync(stream);
                }

                model.Imagen = nombreArchivo;
            }

            using var connection = new SqlConnection(_connectionString);
            string sql = @"
            INSERT INTO [ViajeVDT].[dbo].[usuario]
                (nombre, apellido, telefono, clave, imagen, activo, rol, email, userName,
                 Auth2FAValidator, Auth2FACode, SecurityStamp, correoAD, contrasena)
            VALUES
                (@Nombre, @Apellido, @Telefono, @Clave, @Imagen, @Activo, @Rol, @Email, @UserName,
                 @Auth2FAValidator, @Auth2FACode, @SecurityStamp, @CorreoAD, @Contrasena);";

            await connection.ExecuteAsync(sql, new
            {
                model.Nombre,
                model.Apellido,
                model.Telefono,
                model.Clave,
                model.Imagen,
                model.Activo,
                model.Rol,
                model.Email,
                model.UserName,
                model.Auth2FAValidator,
                model.Auth2FACode,
                model.SecurityStamp,
                model.CorreoAD,
                model.Contrasena
            });

            TempData["Success"] = "✅ Usuario creado correctamente.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"❌ Error al guardar: {ex.Message}";
            return RedirectToAction("Index");
        }
    }

}
