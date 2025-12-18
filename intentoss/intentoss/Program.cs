using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using intentoss.Data;
using intentoss.Models;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Configuración de la cadena de conexión y DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 🔹 Configuración de Identity con roles
builder.Services.AddDefaultIdentity<Usuario>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Cambia a true si quieres correo confirmado
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

// 🔹 Agregar servicios para controladores y Razor Pages
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

var app = builder.Build();

// 🔹 Pipeline de solicitud HTTP
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage(); // Página de errores detallada en desarrollo
}
else
{
    app.UseExceptionHandler("/Home/Error"); // Página de error genérica en producción
    app.UseHsts(); // HTTP Strict Transport Security
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// 🔹 Middleware de autenticación y autorización
app.UseAuthentication();
app.UseAuthorization();

// 🔹 Mapear rutas
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
