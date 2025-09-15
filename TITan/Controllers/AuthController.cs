using Common.Data.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Caching.Memory;
using System.Data;
using System.Security.Claims;
using System.Text;
using TITan.Helpers;
using TITan.Models;

namespace TITan.Controllers
{

    [Authorize(AuthenticationSchemes = OpenIdConnectDefaults.AuthenticationScheme)]
    public class AuthController : Controller
    {


        // Propiedades de extensión y repositorios de la clase
        private readonly UserManager<Usuario> _userManager;
        private readonly SignInManager<Usuario> _signInManager;
        //private readonly ISecurityHelpers _securityHelpers;
        private readonly IMemoryCache _cache;
        private readonly IConfiguration _configuration;
        private readonly IRepository<Rol> _repositoryRol;
        //private readonly ISecurityHelpers _securityHelpers;
        // private readonly IEmailHelper _emailHelper;
        //private readonly IHttpContextAccessor _httpContextAccessor;

        //private readonly IRepositorieUsuario _repositorieUsuario;


        public AuthController(UserManager<Usuario> userManager,
           SignInManager<Usuario> signInManager, IMemoryCache cache,
           IConfiguration configuration, IRepository<Rol> repositoryRol /*IEmailHelper emailHelper*/)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _cache = cache;
            _configuration = configuration;
            _repositoryRol = repositoryRol;
            //_securityHelpers = securityHelpers;
           // _emailHelper = emailHelper;
            
        }

        
        [HttpGet]
        public async Task<IActionResult> Index()
        {

            return View();
        }

        [Authorize(AuthenticationSchemes = OpenIdConnectDefaults.AuthenticationScheme)]
        [HttpGet]
        public IActionResult Login()
        {

            //new AuthenticationProperties { RedirectUri = "/Account/PostLogin" }, OpenIdConnectDefaults.AuthenticationScheme;
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {

            string message = "";  //_configuration.GetSection("SMS:InvalidadCredential").Value;
            //Valida el modelo 
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }
            //Busca el usuario por el nombre
            var usuario = await _userManager.FindByNameAsync(modelo.user);

            //Valida si el usuario existe, si la contraseña es correcta y si el usuario tiene activado el 2FA
            if (usuario != null)
            {
                var result = await _signInManager.CheckPasswordSignInAsync(usuario, modelo.password, false);
                if (result.Succeeded)
                {

                    var resultado = await _signInManager.PasswordSignInAsync(modelo.user, modelo.password,
                                    modelo.remember, lockoutOnFailure: false);

                    //Si el resultado es exitoso, obtiene los roles del usuario y lo redirige al index
                    if (resultado.Succeeded)
                    {
                        // Guarda datos en la sesión para usarlos en la vista
                        HttpContext.Session.SetString("UserName", usuario.UserName);
                        HttpContext.Session.SetString("NombreUsuario", usuario.Nombre);
                        HttpContext.Session.SetString("Rol", usuario.Rol); // <-- AGREGADO AQUÍ

                        //var roles = await _userManager.GetRolesAsync(usuario);
                        //await _signInManager.SignInWithClaimsAsync(usuario, modelo.remember,
                        //    _securityHelpers.LoadClaims(usuario, roles.ToList()));
                        return RedirectToAction(nameof(Index), controllerName: "Home");
                    }
                   // else

                    //var verificationCode = Guid.NewGuid().ToString();
                    //// Almacenar código de verificación
                    //usuario.SecurityStamp = verificationCode;
                    //await _userManager.UpdateAsync(usuario);
                    //var code = await _userManager.GenerateUserTokenAsync(usuario, "Email", "EmailConfirmation");
                    //HttpContext.Session.SetString("VerificationCode", code);
                    //HttpContext.Session.SetInt32("CodigoUsuario", usuario.CodigoUsuario);

                        //await _emailHelper.EnviarEmail("Codigo de Verificación", usuario.Email,
                        //    $@"<h2>
                        //        <b>{code}</b>
                        //      </h2>");

                        //return RedirectToAction("Verify");
                }



            }
            //else if (usuario.Auth2FACode == 0)
            //{

            //    //Valida las credenciales de los usuarios
            //    var resultado = await _signInManager.PasswordSignInAsync(modelo.user, modelo.password,
            //        modelo.remember, lockoutOnFailure: false);

            //    //Si el resultado es exitoso, obtiene los roles del usuario y lo redirige al index
            //    if (resultado.Succeeded)
            //    {
            //        var roles = await _userManager.GetRolesAsync(usuario);
                    
            //        return RedirectToAction(nameof(Index), controllerName: "Home");
            //    }
            //    else
            //    {
            //        //En caso de que el usuario no exista o la contraseña sea incorrecta

            //        ModelState.AddModelError(string.Empty, "Usuario o  contraseña es incorrecta");
            //        return View(modelo);
            //    }
            //}

            //En caso de que el usuario no exista o la contraseña sea incorrecta
            ModelState.AddModelError(string.Empty, message);
            return View(modelo);
        }


        [HttpGet]
        public IActionResult Verify()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyCode(VerifyCodeModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var storedCode = HttpContext.Session.GetString("VerificationCode");
            var userId = HttpContext.Session.GetInt32("CodigoUsuario");

            if (storedCode.Trim() == model.Code.Trim())
            {
                // Loguear al usuario correspondiente
                var usuario = await _userManager.FindByIdAsync(userId.ToString());

                _signInManager.SignInAsync(usuario, isPersistent: false);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Código incorrecto, mostrar mensaje de error
                ModelState.AddModelError("", "Código incorrecto. Intente nuevamente.");
                return View(model);
            }
        }

        // GET: /Auth/Register
        [HttpGet]
        public async Task<IActionResult> Register()
        {
            var roles = await _repositoryRol.GetAllAsync();
            ViewBag.roles = new SelectList(roles, "codigoRol", "codigoRol");
            ViewData["roles"] = new SelectList(roles, "codigoRol", "codigoRol");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Usuario usuario)
        {
            //Valida el modelo
            if (!ModelState.IsValid)
            {
                return View(usuario);
            }
            ///creamos el userName
            usuario.UserName = $"{usuario.Nombre.ToUpper()[1]}{usuario.Apellido}";
            //Crea el usuario y lo redirige al index
            var result = await _userManager.CreateAsync(usuario, password: usuario.Clave);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(usuario, isPersistent: true);
                return RedirectToAction(nameof(Index), controllerName: "Home");
            }
            else
            {
                //En caso de que el usuario no se haya creado correctamente se devuelve el modelo con los errores
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                return View(usuario);
            }
        }


        // GET: /Auth/RecoveryPassword
        [HttpGet]
        public IActionResult RecoveryPassword(string email, string token)
        {
            var tokenBytes = WebEncoders.Base64UrlDecode(token);
            var decodedToken = Encoding.UTF8.GetString(tokenBytes);
            var model = new ResetPasswordViewModel { Email = email, Token = decodedToken };
            return View(model);
        }

        // GET: /Auth/ConfirmationEmail
        [HttpGet]
        public IActionResult ConfirmationEmail()
        {
            return View();
        }

        // GET: /Auth/ForgotPassword
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }


        [HttpGet]
        public async Task<IActionResult> InfoUser(string name)
        {
            var modelo = await _signInManager.UserManager.FindByNameAsync(name);
            modelo.Auth2FAValidator = modelo.Auth2FACode == 1 ? true : false;
            return View(modelo);
        }


        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));

        }

    }
}
