using Common;
using Common.Data.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Display;
using Serilog.Sinks.Email;
using System.Globalization;
using System.Net;
using TITan.Helpers;
using TITan.Models.Jolidey;
using TITan.Repositories.Security;
using Dapper;
using TITan.Controllers;
using QuestPDF.Infrastructure;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpContextAccessor(); // en Program.cs si usas .NET 6 o superior


// agregar mas espacio al recibir datos OJO Esto ayuda a que pueda recibir muchos datos sin que se congele la pagina
builder.WebHost.ConfigureKestrel(options =>
{
    options.Limits.MaxRequestBodySize = 104857600; // 100MB
});
// paso 10.1
//builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
//                .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));



builder.Services.AddControllersWithViews(opt =>
{
    var policy = new AuthorizationPolicyBuilder()
       .RequireAuthenticatedUser()
       .Build();
    opt.Filters.Add(new AuthorizeFilter(policy));
});

// Configurar la cultura global
var supportedCultures = new[] { "es-ES" }; // Ejemplo de culturas soportadas (UK y España)
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("es-ES"), // Cultura por defecto
    SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
    SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
};

builder.Services.Configure<RequestLocalizationOptions>(options => options = localizationOptions);

builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddRazorPages().AddMicrosoftIdentityUI().AddRazorRuntimeCompilation();
builder.Services.AddTransient(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddTransient<IUserStore<Usuario>, UsuarioStore>();
builder.Services.AddTransient<SignInManager<Usuario>>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<IRepositorieSmtpEmail, RepositorieSmtpEmail>();
builder.Services.Configure<DataProtectionTokenProviderOptions>(opt => opt.TokenLifespan = TimeSpan.FromHours(10));
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<IRepositorieSmtpEmail, RepositorieSmtpEmail>();
builder.Services.AddScoped<IUtilsHelpers, UtilsHelpers>();
builder.Services.Configure<JolideySettings>(builder.Configuration.GetSection("Jolidey"));
builder.Services.AddScoped<IJolideyApiRepository, JolideyApiRepository>();
builder.Services.AddScoped<IServicioHelpers, ServicioHelpers>();
builder.Services.AddTransient<MapaWebController>();
Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;


builder.Services.AddIdentityCore<Usuario>(opt =>
{
    opt.Password.RequireDigit = true;
    opt.Password.RequireLowercase = true;
    opt.Password.RequireUppercase = true;
    opt.Password.RequireNonAlphanumeric = true;
}).AddErrorDescriber<MensajesError>().AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = IdentityConstants.ApplicationScheme;
    options.DefaultAuthenticateScheme = IdentityConstants.ApplicationScheme;
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;

})
.AddCookie(IdentityConstants.ApplicationScheme, opt =>
{
    opt.Cookie.Name = "Identity.Cookie";
    opt.ExpireTimeSpan = TimeSpan.FromDays(1);
    opt.LoginPath = "/Auth/Login";
    opt.Cookie.HttpOnly = true;
    opt.AccessDeniedPath = "/Auth/Denied";

}).AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"));

builder.Services.AddSession(o =>
{

    o.IdleTimeout = TimeSpan.FromMinutes(5); // Tiempo de expiración de la sesión.
    o.Cookie.HttpOnly = true; // El cookie de sesión solo será accesible desde el servidor.
    o.Cookie.IsEssential = true; // Hace
});


builder.Services.AddLogging();



builder.Services.AddAuthorization(opt =>
{
    //if (roles != null)
    //{
    //    foreach (var rol in roles)
    //    {
    opt.AddPolicy("Rol", policy => policy.RequireRole("Administrador"));
    //    }
    //}

    //opt.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
    //opt.AddPolicy("Asignador", policy => policy.RequireRole("Asignador"));
    //opt.AddPolicy("Operdador", policy => policy.RequireRole("Operdador"));
    //opt.AddPolicy("SuperAdmin", policy => policy.RequireRole("SuperAdmin"));
});


//builder.Services.AddScoped<IEmailHelper, EmailHelper>();
builder.Services.AddLogging();
//builder.Host.UseSerilog();



var emailConnectionInfo = new EmailSinkOptions { From = "info@grupovdt.net", 
    To = new List<string>() { "nachelyprueba21@gmail.com" }, 
    Host = "smtp.1und1.de", IsBodyHtml = true, 
    Body = new MessageTemplateTextFormatter("{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} User: {UserId} {UserName} [{Level}] {Message}{NewLine}{Exception}"), 
    Port = 587, Credentials = new NetworkCredential("info@grupovdt.net", "Sa3ncav1%#1"), Subject = new MessageTemplateTextFormatter("Ha ocurrido un error en la aplicación", null), }; 

Log.Logger = new LoggerConfiguration().MinimumLevel.Information().Enrich.FromLogContext().WriteTo.Console(outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {UserId} {UserName} {Message:lj}{NewLine}{Exception}").WriteTo.File("C:\\inetpub\\wwwroot\\backTitan\\Log\\log.txt",
    rollingInterval: RollingInterval.Day, fileSizeLimitBytes: 1_000_000, retainedFileCountLimit: 10, outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {UserId} {UserName} {Message:lj}{NewLine}{Exception}").WriteTo.Email(emailConnectionInfo, 
    restrictedToMinimumLevel: LogEventLevel.Error).CreateLogger();

// ? Configura la licencia de QuestPDF ANTES de Build/Run
QuestPDF.Settings.License = LicenseType.Community;


var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession(); // Agrega este middleware antes de UseEndpoints.
app.UseAuthentication();
app.UseAuthorization();
app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");
app.Run();
