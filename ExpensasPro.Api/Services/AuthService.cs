using System.Security.Cryptography;
using ExpensasPro.Api.Data;
using ExpensasPro.Api.Entities;
using ExpensasPro.Api.Services.Email;
using ExpensasPro.Api.Services.Email.Interfaces;
using ExpensasPro.Api.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ExpensasPro.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly UserManager<Usuario> _userManager;
    private readonly IEmailService _emailService;
    
    public AuthService(AppDbContext context, UserManager<Usuario> userManager, IEmailService emailService)
    {
        _context = context;
        _userManager = userManager;
        _emailService = emailService;
    }
    
    public async Task RecuperarPasswordAsync(string email)
    {
        var emailNormalizado = email.Trim();

        var usuario = await _userManager.FindByEmailAsync(emailNormalizado);

        if (usuario is null || !usuario.Activo)
            return;

        var passwordProvisoria = GenerarPasswordProvisoria(12);

        var resetToken = await _userManager.GeneratePasswordResetTokenAsync(usuario);
        var result = await _userManager.ResetPasswordAsync(usuario, resetToken, passwordProvisoria);

        if (!result.Succeeded)
        {
            var errores = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"No se pudo restablecer la contraseña: {errores}");
        }
        
        var emailTemplate = EmailTemplates.RecuperarPassword(
            usuario: usuario.Email,
            nombreCompleto: $"{usuario.Nombre} {usuario.Apellido}",
            passwordGenerada: passwordProvisoria
        );

        await _emailService.SendAsync(new EmailMessage
        {
            To = new List<string> { usuario.Email },
            Subject = "Solicitud de recuperación de contraseña",
            Body = emailTemplate,
            IsHtml = true
        });
    }
    private static string GenerarPasswordProvisoria(int longitud)
    {
        const string mayusculas = "ABCDEFGHJKLMNPQRSTUVWXYZ";
        const string minusculas = "abcdefghijkmnopqrstuvwxyz";
        const string numeros = "23456789";
        const string especiales = "!@#$%*?";
        const string todos = mayusculas + minusculas + numeros + especiales;

        var chars = new char[longitud];

        // Garantizar al menos un carácter de cada grupo
        chars[0] = mayusculas[RandomNumberGenerator.GetInt32(mayusculas.Length)];
        chars[1] = minusculas[RandomNumberGenerator.GetInt32(minusculas.Length)];
        chars[2] = numeros[RandomNumberGenerator.GetInt32(numeros.Length)];
        chars[3] = especiales[RandomNumberGenerator.GetInt32(especiales.Length)];

        for (var i = 4; i < longitud; i++)
        {
            chars[i] = todos[RandomNumberGenerator.GetInt32(todos.Length)];
        }

        // Mezclar posiciones usando Fisher-Yates con RandomNumberGenerator
        for (var i = chars.Length - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }
}