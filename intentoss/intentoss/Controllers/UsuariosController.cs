using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using intentoss.Models;

namespace intentoss.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly UserManager<Usuario> _userManager;

        public UsuariosController(UserManager<Usuario> userManager)
        {
            _userManager = userManager;
        }

        // LISTA DE USUARIOS
        public async Task<IActionResult> Index()
        {
            var usuarios = await _userManager.Users.ToListAsync();
            return View(usuarios);
        }

        // DETALLES
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // CREAR USUARIO
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Usuario usuario, string password)
        {
            if (ModelState.IsValid)
            {
                var resultado = await _userManager.CreateAsync(usuario, password);

                if (resultado.Succeeded)
                    return RedirectToAction(nameof(Index));

                foreach (var error in resultado.Errors)
                    ModelState.AddModelError("", error.Description);
            }

            return View(usuario);
        }

        // EDITAR
        public async Task<IActionResult> Edit(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Usuario usuario)
        {
            var userBD = await _userManager.FindByIdAsync(usuario.Id);

            if (userBD == null) return NotFound();

            userBD.NombreCompleto = usuario.NombreCompleto;
            userBD.Documento = usuario.Documento;
            userBD.Email = usuario.Email;
            userBD.UserName = usuario.UserName;

            await _userManager.UpdateAsync(userBD);

            return RedirectToAction(nameof(Index));
        }

        // ELIMINAR
        public async Task<IActionResult> Delete(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario != null)
                await _userManager.DeleteAsync(usuario);

            return RedirectToAction(nameof(Index));
        }
    }
}

