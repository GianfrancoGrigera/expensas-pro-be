namespace ExpensasPro.Services.Services.Interfaces;

public interface ICurrentUserService
{
    int? UsuarioId { get; }
    bool IsAdmin { get; }
}