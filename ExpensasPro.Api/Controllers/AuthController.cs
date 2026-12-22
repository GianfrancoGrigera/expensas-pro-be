using ExpensasPro.Data.Entities;
using ExpensasPro.Services.DTOs.Auth;
using ExpensasPro.Services.Services;
using ExpensasPro.Services.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExpensasPro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly RoleManager<Rol> _roleManager;
    private readonly JwtTokenService _jwtTokenService;
    private readonly IAuthService _authService;

    public AuthController(
        UserManager<Usuario> userManager,
        RoleManager<Rol> roleManager,
        JwtTokenService jwtTokenService,
        IAuthService authService)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _jwtTokenService = jwtTokenService;
        _authService = authService;
    }
    
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var usuario = await _userManager.FindByEmailAsync(request.Email);
        if (usuario is null || !usuario.Activo)
            return Unauthorized(new { message = "Credenciales inválidas o usuario inactivo." });

        var passwordValida = await _userManager.CheckPasswordAsync(usuario, request.Password);
        if (!passwordValida)
            return Unauthorized(new { message = "Credenciales inválidas o usuario inactivo." });

        var roles = await _userManager.GetRolesAsync(usuario);
        var (token, expiration) = _jwtTokenService.GenerateToken(usuario, roles);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            UsuarioId = usuario.Id,
            Email = usuario.Email!,
            NombreCompleto = $"{usuario.Nombre} {usuario.Apellido}".Trim(),
            Rol = roles.FirstOrDefault()
        });
    }
    
    [HttpPost("register")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto request)
    {
        var existeUsuario = await _userManager.FindByEmailAsync(request.Email);
        if (existeUsuario is not null)
            return BadRequest(new { message = "El email ya está registrado." });

        var rolAsignado = string.IsNullOrWhiteSpace(request.Rol) ? "Operador" : request.Rol;
        if (!await _roleManager.RoleExistsAsync(rolAsignado))
            return BadRequest(new { message = $"El rol '{rolAsignado}' no existe." });

        var nuevoUsuario = new Usuario
        {
            UserName = request.Email,
            Email = request.Email,
            Nombre = request.Nombre,
            Apellido = request.Apellido,
            Activo = true,
            EmailConfirmed = true
        };

        var resultado = await _userManager.CreateAsync(nuevoUsuario, request.Password);
        if (!resultado.Succeeded)
            return BadRequest(new { errors = resultado.Errors.Select(e => e.Description) });

        await _userManager.AddToRoleAsync(nuevoUsuario, rolAsignado);

        var roles = await _userManager.GetRolesAsync(nuevoUsuario);
        var (token, expiration) = _jwtTokenService.GenerateToken(nuevoUsuario, roles);

        return Ok(new AuthResponseDto
        {
            Token = token,
            Expiration = expiration,
            UsuarioId = nuevoUsuario.Id,
            Email = nuevoUsuario.Email,
            NombreCompleto = $"{nuevoUsuario.Nombre} {nuevoUsuario.Apellido}".Trim(),
            Rol = roles.FirstOrDefault()
        });
    }
    
    [HttpPost("recuperar-password")]
    [AllowAnonymous]
    public async Task<IActionResult> RecuperarPassword([FromBody] RecuperarPasswordRequestDto dto)
    {
        await _authService.RecuperarPasswordAsync(dto.Email);

        return Ok(new
        {
            message = "Si el correo electrónico ingresado se encuentra registrado y activo, recibirás una contraseña provisoria en tu casilla."
        });
    }
    
    [Authorize]
    [HttpPost("cambiar-password")]
    public async Task<IActionResult> CambiarPassword([FromBody] ChangePasswordDto dto)
    {
        var (exito, errores) = await _authService.CambiarPasswordAsync(dto);
        if (!exito)
            return BadRequest(new { errores });

        return Ok(new { mensaje = "Contraseña actualizada correctamente." });
    }
}