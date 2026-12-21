using ExpensasPro.Api.DTOs.Usuarios;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Services.Email;
using ExpensasPro.Api.Services.Email.Interfaces;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class UsuariosController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly RoleManager<Rol> _roleManager; // O IdentityRole si usás string
    private readonly IEmailService _emailService;
    private readonly IConfiguration _configuration;

    public UsuariosController(
        UserManager<Usuario> userManager,
        RoleManager<Rol> roleManager,
        IEmailService emailService,
        IConfiguration configuration)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _emailService = emailService;
        _configuration = configuration;
    }

    [HttpGet]
    public async Task<ActionResult<UsuariosPaginadosDto>> GetUsuarios(
        [FromQuery] string? search,
        [FromQuery] bool? activo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var query = _userManager.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u =>
                u.Nombre.ToLower().Contains(term) ||
                u.Apellido.ToLower().Contains(term) ||
                (u.Email != null && u.Email.ToLower().Contains(term)));
        }

        if (activo.HasValue)
        {
            query = query.Where(u => u.Activo == activo.Value);
        }

        var total = await query.CountAsync();
        var usuarios = await query
            .OrderBy(u => u.Apellido)
            .ThenBy(u => u.Nombre)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var items = new List<UsuarioResponseDto>();
        foreach (var u in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(u);
            items.Add(new UsuarioResponseDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email ?? string.Empty,
                Rol = roles.FirstOrDefault() ?? string.Empty,
                Activo = u.Activo
            });
        }

        return Ok(new UsuariosPaginadosDto
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            Total = total
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UsuarioResponseDto>> GetById(int id)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null)
            return NotFound(new { message = "Usuario no encontrado." });

        var roles = await _userManager.GetRolesAsync(usuario);

        return Ok(new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email ?? string.Empty,
            Rol = roles.FirstOrDefault() ?? string.Empty,
            Activo = usuario.Activo
        });
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResponseDto>> Create([FromBody] UsuarioCreateDto dto)
    {
        var emailNormalizado = dto.Email.Trim().ToLower();

        var existe = await _userManager.FindByEmailAsync(emailNormalizado);
        if (existe is not null)
            return Conflict(new { message = "Ya existe un usuario registrado con ese email." });

        var rolExiste = await _roleManager.RoleExistsAsync(dto.Rol);
        if (!rolExiste)
            return BadRequest(new { message = $"El rol '{dto.Rol}' no existe en el sistema." });

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Apellido = dto.Apellido.Trim(),
            Email = emailNormalizado,
            UserName = emailNormalizado,
            EmailConfirmed = true,
            Activo = true
        };

        var result = await _userManager.CreateAsync(usuario, dto.Password);
        if (!result.Succeeded)
        {
            return BadRequest(new
            {
                message = string.Join(" ", result.Errors.Select(e => e.Description))
            });
        }

        var roleResult = await _userManager.AddToRoleAsync(usuario, dto.Rol);
        if (!roleResult.Succeeded)
        {
            return BadRequest(new
            {
                message = "Usuario creado, pero no se pudo asignar el rol."
            });
        }

        var emailTemplate = EmailTemplates.Bienvenida(
            nombre: $"{usuario.Nombre} {usuario.Apellido}",
            email: usuario.Email,
            passwordTemporal: dto.Password,
            loginUrl: $"{_configuration["WebUrl"]}/login"
        );

        await _emailService.SendAsync(new EmailMessage
        {
            To = new List<string> { usuario.Email },
            Subject = "Bienvenido a ExpensasPro - Tus credenciales de acceso",
            Body = emailTemplate,
            IsHtml = true
        });

        return CreatedAtAction(nameof(GetById), new { id = usuario.Id }, new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Rol = dto.Rol,
            Activo = usuario.Activo
        });
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<UsuarioResponseDto>> Update(int id, [FromBody] UsuarioUpdateDto dto)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null)
            return NotFound(new { message = "Usuario no encontrado." });

        var emailNormalizado = dto.Email.Trim().ToLower();
        var duplicado = await _userManager.FindByEmailAsync(emailNormalizado);
        if (duplicado is not null && duplicado.Id != id)
            return Conflict(new { message = "Ya existe otro usuario con ese email." });

        var rolExiste = await _roleManager.RoleExistsAsync(dto.Rol);
        if (!rolExiste)
            return BadRequest(new { message = $"El rol '{dto.Rol}' no existe en el sistema." });

        // La contraseña NO se modifica en la edición
        usuario.Nombre = dto.Nombre.Trim();
        usuario.Apellido = dto.Apellido.Trim();
        usuario.Email = emailNormalizado;
        usuario.UserName = emailNormalizado;

        var updateResult = await _userManager.UpdateAsync(usuario);
        if (!updateResult.Succeeded)
        {
            return BadRequest(new
            {
                message = string.Join(" ", updateResult.Errors.Select(e => e.Description))
            });
        }

        // Actualizar rol si cambió
        var rolesActuales = await _userManager.GetRolesAsync(usuario);
        if (!rolesActuales.Contains(dto.Rol))
        {
            if (rolesActuales.Any())
                await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);

            await _userManager.AddToRoleAsync(usuario, dto.Rol);
        }

        return Ok(new UsuarioResponseDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Rol = dto.Rol,
            Activo = usuario.Activo
        });
    }

    [HttpPatch("{id:int}/desactivar")]
    public async Task<IActionResult> Desactivar(int id)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null)
            return NotFound(new { message = "Usuario no encontrado." });

        usuario.Activo = false;
        await _userManager.UpdateAsync(usuario);
        return Ok(new { message = "Usuario desactivado correctamente." });
    }

    [HttpPatch("{id:int}/activar")]
    public async Task<IActionResult> Activar(int id)
    {
        var usuario = await _userManager.FindByIdAsync(id.ToString());
        if (usuario is null)
            return NotFound(new { message = "Usuario no encontrado." });

        usuario.Activo = true;
        await _userManager.UpdateAsync(usuario);
        return Ok(new { message = "Usuario activado correctamente." });
    }
}