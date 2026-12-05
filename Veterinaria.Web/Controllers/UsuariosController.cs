using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Veterinaria.Abstracciones.Modelos;
using Veterinaria.Web.ServiceGateway;

namespace Veterinaria.Web.Controllers;

[Authorize(Roles = "Administrador")]
public class UsuariosController : Controller
{
    private readonly IUsuarioApiServicio _usuarios;
    private readonly IMapper _mapper;

    public UsuariosController(IUsuarioApiServicio usuarios, IMapper mapper)
    {
        _usuarios = usuarios;
        _mapper = mapper;
    }

    // GET /Usuarios
    public async Task<IActionResult> Index()
    {
        var usuarios = await _usuarios.ListarAsync();
        ViewData["Title"] = "Usuarios";
        ViewData["Total"] = usuarios.Count;
        return View(usuarios);
    }

    // GET /Usuarios/Create
    public async Task<IActionResult> Create()
    {
        await CargarRoles();
        ViewData["Title"] = "Nuevo usuario";
        return View(new UsuarioRequest());
    }

    // POST /Usuarios/Create
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UsuarioRequest usuario)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _usuarios.AgregarAsync(usuario);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarRoles();
        ViewData["Title"] = "Nuevo usuario";
        return View(usuario);
    }

    // GET /Usuarios/Edit/{id}
    public async Task<IActionResult> Edit(Guid id)
    {
        var usuario = await _usuarios.ObtenerAsync(id);
        if (usuario is null) return NotFound();

        await CargarRoles();
        ViewData["Title"] = "Editar usuario";
        ViewData["Id"] = id;
        return View(_mapper.Map<UsuarioActualizarRequest>(usuario));
    }

    // POST /Usuarios/Edit/{id}
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UsuarioActualizarRequest usuario)
    {
        if (ModelState.IsValid)
        {
            var (exito, mensaje) = await _usuarios.EditarAsync(id, usuario);
            if (exito)
            {
                TempData["Mensaje"] = mensaje;
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, mensaje);
        }

        await CargarRoles();
        ViewData["Title"] = "Editar usuario";
        ViewData["Id"] = id;
        return View(usuario);
    }

    private async Task CargarRoles()
    {
        var roles = await _usuarios.RolesAsync();
        ViewData["Roles"] = new SelectList(roles, nameof(RolResponse.Id), nameof(RolResponse.Nombre));
    }
}
